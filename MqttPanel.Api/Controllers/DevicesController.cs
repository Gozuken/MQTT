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
        if (cmd is not ("on" or "off")) return BadRequest();
        if (Repo.GetById(id) is not { } device) return NotFound();

        device.IsOn = cmd == "on";
        Write.Update(device);
        await mqtt.PublishAsync($"devices/{id}/commands", cmd);
        return Ok();
    }
}
