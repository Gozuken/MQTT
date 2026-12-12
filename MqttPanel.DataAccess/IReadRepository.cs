using System.Linq.Expressions;
using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public interface IReadRepository<T> where T : BaseEntity
{
    List<T> GetAll();
    T? GetById(int id);
    List<T> Find(Expression<Func<T, bool>> filter);
}
