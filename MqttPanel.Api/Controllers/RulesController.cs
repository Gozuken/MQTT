using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/rules")]
public class RulesController(IAlarmService alarms) : ControllerBase
{
    [HttpGet]
    public List<AlarmRule> GetAll(int? deviceId) => alarms.GetRules(deviceId);

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public AlarmRule Add(AlarmRule rule)
    {
        alarms.AddRule(rule);
        return rule;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        alarms.DeleteRule(id);
        return NoContent();
    }
}
