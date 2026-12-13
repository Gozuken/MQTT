using MqttPanel.Core.Models;

namespace MqttPanel.Business.Services;

public interface ITelemetryService
{
    List<Telemetry> GetByDevice(int deviceId);
    void Save(int deviceId, string json);
}
