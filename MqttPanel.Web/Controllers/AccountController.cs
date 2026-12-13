using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Core.Dtos;
using MqttPanel.Web.Services;

namespace MqttPanel.Web.Controllers;

[AllowAnonymous]
public class AccountController(IApiClient api) : Controller
{
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await api.PostAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        var login = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, login.Role),
            new Claim("token", login.Token)
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Devices");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
