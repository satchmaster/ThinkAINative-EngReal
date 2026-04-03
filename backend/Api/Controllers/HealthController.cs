using Microsoft.AspNetCore.Mvc;
using ThinkAINative.Api.Services;

namespace ThinkAINative.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly HealthCheckService _health;
    private readonly LoggingService _log;

    public HealthController(HealthCheckService health, LoggingService log)
    {
        _health = health;
        _log = log;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _log.Log("Health check requested");
        return Ok(_health.GetStatus());
    }
}
