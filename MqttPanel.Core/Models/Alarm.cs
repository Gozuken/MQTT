namespace MqttPanel.Core.Models;

public class Alarm : BaseEntity
{
    public int DeviceId { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
