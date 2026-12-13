using System.Text.Json;
using MQTTnet;

// Sahte cihaz. Kullanım: dotnet run --project MqttPanel.Simulator -- SN-1001
string serialNo = args.Length > 0 ? args[0] : "SN-1001";
bool running = false; // Cihaz her açılışta durmuş başlar
var statusTopic = $"devices/{serialNo}/status";

var client = new MqttClientFactory().CreateMqttClient();
await client.ConnectAsync(new MqttClientOptionsBuilder()
    .WithTcpServer("localhost", 1883)
    // Cihaz aniden kapanırsa broker bizim yerimize "off" yayınlar (Last Will)
    .WithWillTopic(statusTopic).WithWillPayload("off").WithWillRetain()
    .Build());

// Cihaz gerçek durumunu panele bildirir
Task ReportStatus() => client.PublishStringAsync(statusTopic, running ? "on" : "off", retain: true);

client.ApplicationMessageReceivedAsync += async e =>
{
    var command = e.ApplicationMessage.ConvertPayloadToString();
    running = command == "on";
    Console.WriteLine($"Komut alındı: {command}");
    await ReportStatus();
};
await client.SubscribeAsync($"devices/{serialNo}/commands");
await ReportStatus();
Console.WriteLine($"Cihaz {serialNo} bağlandı, komut bekleniyor...");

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
        await client.PublishStringAsync($"devices/{serialNo}/telemetry", json);
        Console.WriteLine(json);
    }
    await Task.Delay(3000);
}
