using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface IAuthService
{
    User? Login(string username, string password);
    bool Register(string username, string password, string role);
}
