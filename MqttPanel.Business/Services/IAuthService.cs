using MqttPanel.Core.Dtos;

namespace MqttPanel.Business.Services;

public interface IAuthService
{
    LoginResponse? Login(string username, string password);
    void AddUser(string username, string password, string role);
}
