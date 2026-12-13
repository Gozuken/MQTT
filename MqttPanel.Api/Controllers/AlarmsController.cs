using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/alarms")]
public class AlarmsController(IAlarmService alarms) : ControllerBase
{
    [HttpGet]
    public List<Alarm> GetAll(int? deviceId) => alarms.GetAlarms(deviceId);
}
