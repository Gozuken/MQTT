using System.Text.Json;
using MQTTnet;

int deviceId = args.Length > 0 ? int.Parse(args[0]) : 1;
bool running = false;
var statusTopic = $"devices/{deviceId}/status";

var client = new MqttClientFactory().CreateMqttClient();
await client.ConnectAsync(new MqttClientOptionsBuilder()
    .WithTcpServer("localhost", 1883)
    .WithWillTopic(statusTopic).WithWillPayload("off").WithWillRetain()
    .Build());

Task ReportStatus() => client.PublishStringAsync(statusTopic, running ? "on" : "off", retain: true);

client.ApplicationMessageReceivedAsync += async e =>
{
    var cmd = e.ApplicationMessage.ConvertPayloadToString();
    running = cmd == "on";
    Console.WriteLine($"Komut alındı: {cmd}");
    await ReportStatus();
};
await client.SubscribeAsync($"devices/{deviceId}/commands");
await ReportStatus();
Console.WriteLine($"Cihaz {deviceId} bağlandı, komut bekleniyor...");

var random = new Random();
while (true)
{
    if (running)
    {
        var json = JsonSerializer.Serialize(new
        {
            temperature = Math.Round(20 + random.NextDouble() * 15, 1),
            humidity = Math.Round(30 + random.NextDouble() * 40, 1)
        });
        await client.PublishStringAsync($"devices/{deviceId}/telemetry", json);
        Console.WriteLine(json);
    }
    await Task.Delay(3000);
}
