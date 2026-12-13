using MqttPanel.Business.Checks;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Services;

public class AlarmService(
    IRepository<AlarmRule> rules,
    IRepository<Alarm> alarms,
    IEnumerable<IThresholdCheck> checks) : IAlarmService
{
    public List<Alarm> GetAlarms(int? deviceId) =>
        alarms.Find(a => deviceId == null || a.DeviceId == deviceId).OrderByDescending(a => a.CreatedAt).ToList();

    public List<AlarmRule> GetRules(int? deviceId) =>
        rules.Find(r => deviceId == null || r.DeviceId == deviceId);

    public void AddRule(AlarmRule rule) => rules.Add(rule);

    public void DeleteRule(int id) => rules.Delete(id);

    // Alarm sadece değer eşiği ilk aştığında oluşur, eşik üstünde kaldıkça tekrar oluşmaz
    public void Check(Telemetry telemetry)
    {
        foreach (var rule in rules.Find(r => r.DeviceId == telemetry.DeviceId && r.Metric == telemetry.Metric))
        {
            var check = checks.First(c => c.Operator == rule.Operator);
            var triggered = check.IsTriggered(telemetry.Value, rule.Threshold);
            if (triggered == rule.IsActive) continue; // Durum değişmedi

            rule.IsActive = triggered;
            rules.Update(rule);
            if (triggered)
                alarms.Add(new Alarm
                {
                    DeviceId = telemetry.DeviceId,
                    Message = $"{telemetry.Metric} = {telemetry.Value} ({rule.Operator} {rule.Threshold})"
                });
        }
    }
}
