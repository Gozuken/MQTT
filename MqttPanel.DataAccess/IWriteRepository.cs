using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public interface IWriteRepository<T> where T : BaseEntity
{
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
}
