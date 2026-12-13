using System.Text.Json;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Services;

public class TelemetryService(IRepository<Telemetry> repo, IAlarmService alarms) : ITelemetryService
{
    public List<Telemetry> GetByDevice(int deviceId) =>
        repo.Find(t => t.DeviceId == deviceId).OrderByDescending(t => t.CreatedAt).Take(50).ToList();

    // json örneği: {"temperature":24.5,"humidity":40}
    public void Save(int deviceId, string json)
    {
        var values = JsonSerializer.Deserialize<Dictionary<string, double>>(json)!;
        foreach (var (metric, value) in values)
        {
            var telemetry = new Telemetry { DeviceId = deviceId, Metric = metric, Value = value };
            repo.Add(telemetry);
            alarms.Check(telemetry);
        }
    }
}
