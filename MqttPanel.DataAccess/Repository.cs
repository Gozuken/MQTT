using System.Linq.Expressions;
using MqttPanel.Data;
using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public class Repository<T>(AppDbContext db) : IRepository<T> where T : BaseEntity
{
    public List<T> GetAll() => db.Set<T>().ToList();

    public T? GetById(int id) => db.Set<T>().Find(id);

    public List<T> Find(Expression<Func<T, bool>> filter) => db.Set<T>().Where(filter).ToList();

    public void Add(T entity)
    {
        db.Add(entity);
        db.SaveChanges();
    }

    public void Update(T entity)
    {
        db.Update(entity);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity == null) return;
        db.Remove(entity);
        db.SaveChanges();
    }
}
