using System.Text.Json;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public class TelemetryService(IWriteRepository<Telemetry> repo, IAlarmChecker alarmChecker) : ITelemetryService
{
    public void Save(int deviceId, string json)
    {
        var values = JsonSerializer.Deserialize<Dictionary<string, double>>(json)!;
        foreach (var (metric, value) in values)
        {
            var telemetry = new Telemetry { DeviceId = deviceId, Metric = metric, Value = value };
            repo.Add(telemetry);
            alarmChecker.Check(telemetry);
        }
    }
}
