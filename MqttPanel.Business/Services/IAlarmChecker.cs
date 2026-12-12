using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface IAlarmChecker
{
    void Check(Telemetry telemetry);
}
