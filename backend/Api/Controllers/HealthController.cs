using Microsoft.AspNetCore.Mvc;
using ThinkAINative.Api.Services;

namespace ThinkAINative.Api.Controllers;

// TAIND-17 (BLOCKED): Rare failures here should eventually map through the same normalized error contract as other endpoints.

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
        // TAIND-17: Future — unhandled exceptions from _health could be normalized by ErrorHandlingMiddleware (not wired yet).
        _log.Log("Health check requested");
        return Ok(_health.GetStatus());
    }
}
