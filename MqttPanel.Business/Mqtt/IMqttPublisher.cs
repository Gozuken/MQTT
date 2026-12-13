namespace MqttPanel.Business.Mqtt;

public interface IMqttPublisher
{
    Task PublishAsync(string topic, string payload);
}
