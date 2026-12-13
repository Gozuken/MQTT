using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Business.Workers;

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

    // devices/{id}/telemetry: ölçümü kaydet
    private Task OnTelemetry(string topic, string payload)
    {
        try
        {
            using var scope = scopes.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITelemetryService>().Save(DeviceId(topic), payload);
        }
        catch (Exception ex)
        {
            log.LogError("Ölçüm işlenemedi ({Topic}): {Message}", topic, ex.Message);
        }
        return Task.CompletedTask;
    }

    // devices/{id}/status: cihazın bildirdiği durumu kaydet
    private Task OnStatus(string topic, string payload)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var devices = scope.ServiceProvider.GetRequiredService<IRepository<Device>>();
            var device = devices.GetById(DeviceId(topic)) ?? throw new InvalidOperationException("Kayıtsız cihaz");
            device.IsOn = payload == "on";
            devices.Update(device);
        }
        catch (Exception ex)
        {
            log.LogError("Durum işlenemedi ({Topic}): {Message}", topic, ex.Message);
        }
        return Task.CompletedTask;
    }

    private static int DeviceId(string topic) => int.Parse(topic.Split('/')[1]);
}
