using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MqttPanel.Business.Services;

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
                await subscriber.SubscribeAsync("devices/+/telemetry", OnMessage);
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

    private Task OnMessage(string topic, string payload)
    {
        try
        {
            var deviceId = int.Parse(topic.Split('/')[1]);
            using var scope = scopes.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITelemetryService>().Save(deviceId, payload);
        }
        catch (Exception ex)
        {
            log.LogError("Mesaj işlenemedi ({Topic}): {Message}", topic, ex.Message);
        }
        return Task.CompletedTask;
    }
}
