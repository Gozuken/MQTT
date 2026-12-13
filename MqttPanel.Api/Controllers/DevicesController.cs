using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/devices")]
public class DevicesController(IDeviceService devices) : ControllerBase
{
    [HttpGet]
    public List<Device> GetAll() => devices.GetAll();

    [HttpGet("{id}")]
    public ActionResult<Device> Get(int id) => devices.Get(id) is { } device ? device : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Add(Device device) =>
        devices.Add(device) ? Ok(device) : Conflict("Bu seri numarası zaten kayıtlı.");

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        devices.Delete(id);
        return NoContent();
    }

    // Cihaza "on" / "off" komutu gönderir. Durum, cihaz onaylayınca değişir.
    [HttpPost("{id}/command/{command}")]
    public async Task<IActionResult> Command(int id, string command)
    {
        if (command is not ("on" or "off")) return BadRequest();
        return await devices.SendCommand(id, command) ? Accepted() : NotFound();
    }
}
