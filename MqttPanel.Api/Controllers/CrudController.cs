using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public abstract class CrudController<T>(IRepository<T> repo) : ReadController<T>(repo) where T : BaseEntity
{
    protected readonly IWriteRepository<T> Write = repo;

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public virtual T Create(T entity)
    {
        Write.Add(entity);
        return entity;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, T entity)
    {
        entity.Id = id;
        Write.Update(entity);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        Write.Delete(id);
        return NoContent();
    }
}
