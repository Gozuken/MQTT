namespace MqttPanel.Business.Checks;

public class GreaterThanCheck : IThresholdCheck
{
    public string Operator => ">";
    public bool IsTriggered(double value, double threshold) => value > threshold;
}
