using Microsoft.AspNetCore.Mvc;
using MqttPanel.Core.Models;
using MqttPanel.Web.Services;

namespace MqttPanel.Web.Controllers;

public class AlarmsController(IApiClient api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var alarms = await api.GetAsync<List<Alarm>>("api/alarms");
        var devices = await api.GetAsync<List<Device>>("api/devices");
        ViewBag.DeviceNames = devices!.ToDictionary(d => d.Id, d => d.Name);
        return View(alarms!.OrderByDescending(a => a.CreatedAt).ToList());
    }
}
