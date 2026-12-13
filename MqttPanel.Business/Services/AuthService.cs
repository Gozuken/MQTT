using Microsoft.AspNetCore.Identity;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Services;

public class AuthService(IRepository<User> users) : IAuthService
{
    private readonly PasswordHasher<User> _hasher = new();

    public User? Login(string username, string password)
    {
        var user = users.Find(u => u.Username == username).FirstOrDefault();
        if (user == null) return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public bool Register(string username, string password, string role)
    {
        if (users.Find(u => u.Username == username).Any()) return false;

        var user = new User { Username = username, Role = role };
        user.PasswordHash = _hasher.HashPassword(user, password);
        users.Add(user);
        return true;
    }
}
