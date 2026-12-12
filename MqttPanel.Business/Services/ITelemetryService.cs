namespace MqttPanel.Business.Services;

public interface ITelemetryService
{
    void Save(int deviceId, string json);
}
