namespace MqttPanel.Business.Services;

public interface IMqttPublisher
{
    Task PublishAsync(string topic, string payload);
}
