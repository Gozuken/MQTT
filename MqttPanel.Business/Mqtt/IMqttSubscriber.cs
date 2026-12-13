namespace MqttPanel.Business.Mqtt;

public interface IMqttSubscriber
{
    Task SubscribeAsync(string topic, Func<string, string, Task> onMessage);
}
