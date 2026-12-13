using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MqttPanel.Core.Dtos;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Services;

public class AuthService(IRepository<User> users, IConfiguration config) : IAuthService
{
    private readonly PasswordHasher<User> _hasher = new();

    public LoginResponse? Login(string username, string password)
    {
        var user = users.Find(u => u.Username == username).FirstOrDefault();
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
            return null;

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, user.Username), new Claim(ClaimTypes.Role, user.Role)]),
            Issuer = config["Jwt:Issuer"],
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
        });
        return new LoginResponse(token, user.Role);
    }

    public void AddUser(string username, string password, string role)
    {
        if (users.Find(u => u.Username == username).Any()) return;

        var user = new User { Username = username, Role = role };
        user.PasswordHash = _hasher.HashPassword(user, password);
        users.Add(user);
    }
}
