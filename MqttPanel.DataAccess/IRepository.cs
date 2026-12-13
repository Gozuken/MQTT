using System.Linq.Expressions;
using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public interface IRepository<T> where T : BaseEntity
{
    List<T> GetAll();
    T? GetById(int id);
    List<T> Find(Expression<Func<T, bool>> filter);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
}
