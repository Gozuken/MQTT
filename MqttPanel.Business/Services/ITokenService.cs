using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface ITokenService
{
    string Create(User user);
}
