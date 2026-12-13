using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public abstract class CrudController<T>(IRepository<T> repo) : ReadController<T>(repo) where T : BaseEntity
{
    protected readonly IWriteRepository<T> Write = repo;

    [HttpPost]
    public T Create(T entity)
    {
        Write.Add(entity);
        return entity;
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, T entity)
    {
        entity.Id = id;
        Write.Update(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        Write.Delete(id);
        return NoContent();
    }
}
