using MqttPanel.Core.Models;

namespace MqttPanel.Web.Models;

public record DeviceDetailsViewModel(Device Device, List<Telemetry> Telemetry, List<AlarmRule> Rules, List<Alarm> Alarms);
