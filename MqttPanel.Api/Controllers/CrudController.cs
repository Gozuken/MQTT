using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public abstract class CrudController<T>(IRepository<T> repo) : ReadController<T>(repo) where T : BaseEntity
{
    private readonly IWriteRepository<T> _write = repo;

    [HttpPost]
    public T Create(T entity)
    {
        _write.Add(entity);
        return entity;
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, T entity)
    {
        entity.Id = id;
        _write.Update(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _write.Delete(id);
        return NoContent();
    }
}
