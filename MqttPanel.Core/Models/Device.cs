namespace MqttPanel.Core.Models;

public class Device : BaseEntity
{
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public bool IsOn { get; set; } = false;
}
