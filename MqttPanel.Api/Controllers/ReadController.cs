using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public abstract class ReadController<T>(IReadRepository<T> repo) : ControllerBase where T : BaseEntity
{
    protected readonly IReadRepository<T> Repo = repo;

    [HttpGet]
    public List<T> GetAll() => Repo.GetAll();

    [HttpGet("{id}")]
    public ActionResult<T> Get(int id) => Repo.GetById(id) is { } entity ? entity : NotFound();
}
