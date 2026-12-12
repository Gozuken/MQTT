using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public class AlarmRulesController(IRepository<AlarmRule> repo) : CrudController<AlarmRule>(repo);
