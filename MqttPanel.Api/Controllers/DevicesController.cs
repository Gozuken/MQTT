using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public class DevicesController(IRepository<Device> repo) : CrudController<Device>(repo)
{
    [HttpPost("{id}/command/{cmd}")]
    public async Task<IActionResult> Command(int id, string cmd, [FromServices] IMqttPublisher mqtt)
    {
        await mqtt.PublishAsync($"devices/{id}/commands", cmd);
        return Ok();
    }
}
