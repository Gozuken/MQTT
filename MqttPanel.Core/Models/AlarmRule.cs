namespace MqttPanel.Core.Models;

public class AlarmRule : BaseEntity
{
    public int DeviceId { get; set; }
    public string Metric { get; set; } = "";
    public string Operator { get; set; } = ">";
    public double Threshold { get; set; }
    public bool IsActive { get; set; }
}
