using Microsoft.AspNetCore.Mvc;
using MqttPanel.Core.Models;
using MqttPanel.Web.Models;
using MqttPanel.Web.Services;

namespace MqttPanel.Web.Controllers;

public class DevicesController(IApiClient api) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Alarms = await api.GetAsync<List<Alarm>>("api/alarms");
        return View(await api.GetAsync<List<Device>>("api/devices"));
    }

    public async Task<IActionResult> Details(int id)
    {
        var device = await api.GetAsync<Device>($"api/devices/{id}");
        var telemetry = await api.GetAsync<List<Telemetry>>($"api/telemetry/device/{id}");
        var rules = await api.GetAsync<List<AlarmRule>>("api/alarmrules");
        var alarms = await api.GetAsync<List<Alarm>>("api/alarms");
        return View(new DeviceDetailsViewModel(
            device!,
            telemetry!,
            rules!.Where(r => r.DeviceId == id).ToList(),
            alarms!.Where(a => a.DeviceId == id).OrderByDescending(a => a.CreatedAt).Take(5).ToList()));
    }

    [HttpPost]
    public async Task<IActionResult> Create(Device device)
    {
        await api.PostAsync("api/devices", device);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await api.DeleteAsync($"api/devices/{id}");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Command(int id, string cmd)
    {
        await api.PostAsync<object?>($"api/devices/{id}/command/{cmd}", null);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> AddRule(AlarmRule rule)
    {
        await api.PostAsync("api/alarmrules", rule);
        return RedirectToAction(nameof(Details), new { id = rule.DeviceId });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRule(int id, int deviceId)
    {
        await api.DeleteAsync($"api/alarmrules/{id}");
        return RedirectToAction(nameof(Details), new { id = deviceId });
    }
}
