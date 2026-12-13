using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Dtos;
using MqttPanel.Core.Models;
using MqttPanel.DataAccess;

namespace MqttPanel.Api.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController(IReadRepository<User> read, IWriteRepository<User> write, IAuthService auth)
    : ReadController<User>(read)
{
    [HttpPost]
    public IActionResult Create(RegisterRequest request)
    {
        if (request.Role is not ("Admin" or "User")) return BadRequest();
        return auth.Register(request.Username, request.Password, request.Role) ? Ok() : Conflict();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (Repo.GetById(id)?.Username == User.Identity?.Name) return BadRequest();
        write.Delete(id);
        return NoContent();
    }
}
