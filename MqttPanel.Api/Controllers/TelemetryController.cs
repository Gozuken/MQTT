using Microsoft.AspNetCore.Mvc;
using MqttPanel.DataAccess;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

public class TelemetryController(IReadRepository<Telemetry> repo) : ReadController<Telemetry>(repo)
{
    [HttpGet("device/{deviceId}")]
    public List<Telemetry> ByDevice(int deviceId) =>
        Repo.Find(t => t.DeviceId == deviceId).OrderByDescending(t => t.CreatedAt).Take(50).ToList();
}
