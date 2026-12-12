namespace MqttPanel.Business.Services;

public interface IMqttSubscriber
{
    Task SubscribeAsync(string topic, Func<string, string, Task> onMessage);
}
