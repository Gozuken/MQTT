using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MqttPanel.Business.Services;

namespace MqttPanel.Business.Mqtt;

// Arka planda çalışır, cihazlardan gelen MQTT mesajlarını ilgili servise iletir
public class MqttListener(IMqttSubscriber subscriber, IServiceScopeFactory scopes, ILogger<MqttListener> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await subscriber.SubscribeAsync("devices/+/telemetry", OnTelemetry);
                await subscriber.SubscribeAsync("devices/+/status", OnStatus);
                log.LogInformation("MQTT dinleniyor");
                return;
            }
            catch (Exception ex)
            {
                log.LogWarning("Broker'a bağlanılamadı, 5 sn sonra tekrar: {Message}", ex.Message);
                await Task.Delay(5000, stoppingToken);
            }
        }
    }

    // devices/{seriNo}/telemetry → ölçümü kaydet
    private Task OnTelemetry(string topic, string payload)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var device = scope.ServiceProvider.GetRequiredService<IDeviceService>().GetBySerial(SerialNo(topic));
            if (device == null)
                log.LogWarning("Kayıtsız cihaz: {SerialNo}", SerialNo(topic));
            else
                scope.ServiceProvider.GetRequiredService<ITelemetryService>().Save(device.Id, payload);
        }
        catch (Exception ex)
        {
            log.LogError("Ölçüm işlenemedi ({Topic}): {Message}", topic, ex.Message);
        }
        return Task.CompletedTask;
    }

    // devices/{seriNo}/status → cihazın bildirdiği durumu kaydet
    private Task OnStatus(string topic, string payload)
    {
        try
        {
            using var scope = scopes.CreateScope();
            scope.ServiceProvider.GetRequiredService<IDeviceService>().SetStatus(SerialNo(topic), payload == "on");
        }
        catch (Exception ex)
        {
            log.LogError("Durum işlenemedi ({Topic}): {Message}", topic, ex.Message);
        }
        return Task.CompletedTask;
    }

    private static string SerialNo(string topic) => topic.Split('/')[1];
}
