using MqttPanel.Business.Checks;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public class AlarmChecker(
    IReadRepository<AlarmRule> rules,
    IWriteRepository<Alarm> alarms,
    IEnumerable<IThresholdCheck> checks) : IAlarmChecker
{
    public void Check(Telemetry t)
    {
        foreach (var rule in rules.Find(r => r.DeviceId == t.DeviceId && r.Metric == t.Metric))
        {
            var check = checks.First(c => c.Operator == rule.Operator);
            if (check.IsTriggered(t.Value, rule.Threshold))
                alarms.Add(new Alarm
                {
                    DeviceId = t.DeviceId,
                    Message = $"{t.Metric} = {t.Value} ({rule.Operator} {rule.Threshold})"
                });
        }
    }
}
