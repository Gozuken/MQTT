using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public class AlarmsController(IReadRepository<Alarm> repo) : ReadController<Alarm>(repo);
