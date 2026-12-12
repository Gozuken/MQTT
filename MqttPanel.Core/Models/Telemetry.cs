namespace MqttPanel.Core.Models;

public class Telemetry : BaseEntity
{
    public int DeviceId { get; set; }
    public string Metric { get; set; } = "";
    public double Value { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
