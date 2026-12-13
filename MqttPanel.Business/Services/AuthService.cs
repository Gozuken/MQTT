using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MqttPanel.Core.Dtos;

namespace MqttPanel.Business.Services;

// Kullanıcılar appsettings.json içindeki "Users" listesinden okunur
public class AuthService(IConfiguration config) : IAuthService
{
    public LoginResponse? Login(string username, string password)
    {
        var user = config.GetSection("Users").GetChildren()
            .FirstOrDefault(u => u["Username"] == username && u["Password"] == password);
        if (user == null) return null;

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, user["Role"]!)]),
            Issuer = config["Jwt:Issuer"],
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
        });
        return new LoginResponse(token, user["Role"]!);
    }
}
