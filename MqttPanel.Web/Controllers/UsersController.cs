using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Core.Dtos;
using MqttPanel.Core.Models;
using MqttPanel.Web.Services;

namespace MqttPanel.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController(IApiClient api) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await api.GetAsync<List<User>>("api/users"));

    [HttpPost]
    public async Task<IActionResult> Create(RegisterRequest request)
    {
        var response = await api.PostAsync("api/users", request);
        if (!response.IsSuccessStatusCode) TempData["Error"] = "Kullanıcı eklenemedi. Bu ad kullanılıyor olabilir.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await api.DeleteAsync($"api/users/{id}");
        return RedirectToAction(nameof(Index));
    }
}
