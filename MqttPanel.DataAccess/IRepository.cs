using MqttPanel.Core.Models;

namespace MqttPanel.DataAccess;

public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : BaseEntity;
