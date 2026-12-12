namespace MqttPanel.Business.Checks;

public interface IThresholdCheck
{
    string Operator { get; }
    bool IsTriggered(double value, double threshold);
}
