using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public class DevicesController(IRepository<Device> repo, IMqttPublisher mqtt) : CrudController<Device>(repo)
{
    // Yeni cihaz durmuş başlar; broker'da kalmış eski komut da silinir
    public override Device Create(Device device)
    {
        device.IsOn = false;
        base.Create(device);
        mqtt.PublishAsync($"devices/{device.Id}/commands", "off").Wait();
        return device;
    }

    // Durum burada değişmez, cihaz "status" ile onaylayınca değişir
    [HttpPost("{id}/command/{cmd}")]
    public async Task<IActionResult> Command(int id, string cmd)
    {
        if (cmd is not ("on" or "off")) return BadRequest();
        if (Repo.GetById(id) == null) return NotFound();

        await mqtt.PublishAsync($"devices/{id}/commands", cmd);
        return Accepted();
    }
}
