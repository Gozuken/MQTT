using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface IAlarmService
{
    List<Alarm> GetAlarms(int? deviceId);
    List<AlarmRule> GetRules(int? deviceId);
    void AddRule(AlarmRule rule);
    void DeleteRule(int id);
    void Check(Telemetry telemetry);
}
