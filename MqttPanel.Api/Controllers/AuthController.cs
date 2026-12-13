using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Dtos;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth, ITokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var user = auth.Login(request.Username, request.Password);
        if (user == null) return Unauthorized();

        return new LoginResponse(tokens.Create(user), user.Username, user.Role);
    }
}
