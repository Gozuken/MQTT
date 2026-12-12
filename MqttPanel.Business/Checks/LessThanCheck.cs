namespace MqttPanel.Business.Checks;

public class LessThanCheck : IThresholdCheck
{
    public string Operator => "<";
    public bool IsTriggered(double value, double threshold) => value < threshold;
}
