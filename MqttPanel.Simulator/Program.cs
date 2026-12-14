using System.Text.Json;
using MQTTnet;

// Sahte cihazlar. Her cihaz gerçek bir cihaz gibi Mosquitto'ya kendi bağlantısını açar.
// Kullanım: dotnet run --project MqttPanel.Simulator                     (tüm cihazlar)
//           dotnet run --project MqttPanel.Simulator -- SN-1001 SN-1003  (sadece seçilenler)

// Seri numarası → cihazın ölçtüğü metrikler
var devices = new Dictionary<string, string[]>
{
    ["SN-1001"] = ["temperature", "humidity"],
    ["SN-1002"] = ["temperature", "humidity"],
    ["SN-1003"] = ["light"],
    ["SN-1004"] = ["co2"],
    ["SN-1005"] = ["temperature"],
    ["SN-1006"] = ["temperature", "humidity", "light"],
};

var selected = args.Length > 0 ? args : devices.Keys.ToArray();
await Task.WhenAll(selected.Select(s => RunDevice(s, devices.GetValueOrDefault(s, ["temperature", "humidity"]))));

static async Task RunDevice(string serialNo, string[] metrics)
{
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
        Console.WriteLine($"[{serialNo}] Komut alındı: {command}");
        await ReportStatus();
    };
    await client.SubscribeAsync($"devices/{serialNo}/commands");
    await ReportStatus();
    Console.WriteLine($"[{serialNo}] Bağlandı ({string.Join(", ", metrics)}), komut bekleniyor...");

    while (true)
    {
        if (running)
        {
            var json = JsonSerializer.Serialize(metrics.ToDictionary(m => m, RandomValue));
            await client.PublishStringAsync($"devices/{serialNo}/telemetry", json);
            Console.WriteLine($"[{serialNo}] {json}");
        }
        await Task.Delay(3000);
    }
}

// Her metrik için gerçekçi aralıkta rastgele değer
static double RandomValue(string metric) => metric switch
{
    "temperature" => Math.Round(20 + Random.Shared.NextDouble() * 15, 1), // 20–35 °C
    "humidity" => Math.Round(30 + Random.Shared.NextDouble() * 40, 1),    // %30–70
    "light" => Math.Round(Random.Shared.NextDouble() * 1000),             // 0–1000 lux
    "co2" => Math.Round(400 + Random.Shared.NextDouble() * 1100),         // 400–1500 ppm
    _ => Math.Round(Random.Shared.NextDouble() * 100, 1),
};
