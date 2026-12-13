using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Dtos;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous] // Token almak için giriş yapılmamış olmak gerekir
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request) =>
        auth.Login(request.Username, request.Password) is { } response ? response : Unauthorized();
}
