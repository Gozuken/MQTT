using Microsoft.Extensions.Configuration;
using MQTTnet;

namespace MqttPanel.Business.Mqtt;

// Uygulamadaki tek MQTT bağlantısı. İstemci dışarıya kapalı, sadece Publish/Subscribe açık.
public class MqttConnection : IMqttPublisher, IMqttSubscriber
{
    private readonly IMqttClient _client = new MqttClientFactory().CreateMqttClient();
    private readonly MqttClientOptions _options;

    public MqttConnection(IConfiguration config)
    {
        _options = new MqttClientOptionsBuilder()
            .WithTcpServer(config["Mqtt:Host"], int.Parse(config["Mqtt:Port"]!))
            .Build();
    }

    public async Task PublishAsync(string topic, string payload)
    {
        await ConnectAsync();
        await _client.PublishStringAsync(topic, payload);
    }

    public async Task SubscribeAsync(string topic, Func<string, string, Task> onMessage)
    {
        await ConnectAsync();
        _client.ApplicationMessageReceivedAsync += e =>
        {
            var msg = e.ApplicationMessage;
            // Bu abonelik sadece kendi topic'ine uyan mesajları işler
            if (MqttTopicFilterComparer.Compare(msg.Topic, topic) != MqttTopicFilterCompareResult.IsMatch)
                return Task.CompletedTask;
            return onMessage(msg.Topic, msg.ConvertPayloadToString());
        };
        await _client.SubscribeAsync(topic);
    }

    private async Task ConnectAsync()
    {
        if (!_client.IsConnected) await _client.ConnectAsync(_options);
    }
}
