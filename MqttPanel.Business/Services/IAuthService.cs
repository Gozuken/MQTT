using MqttPanel.Core.Dtos;

namespace MqttPanel.Business.Services;

public interface IAuthService
{
    LoginResponse? Login(string username, string password);
}
