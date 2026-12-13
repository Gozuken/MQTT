using Microsoft.AspNetCore.Mvc;
using MqttPanel.Business.Services;
using MqttPanel.Core.Models;

namespace MqttPanel.Api.Controllers;

[ApiController]
[Route("api/telemetry")]
public class TelemetryController(ITelemetryService telemetry) : ControllerBase
{
    [HttpGet]
    public List<Telemetry> GetByDevice(int deviceId) => telemetry.GetByDevice(deviceId);
}
