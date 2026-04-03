using Microsoft.AspNetCore.Mvc;
using ThinkAINative.Api.Models;
using ThinkAINative.Api.Services;

namespace ThinkAINative.Api.Controllers;

// TAIND-17 (BLOCKED): When centralized error handling is enabled, this controller’s error responses should be
// normalized (e.g. validation vs auth vs server) via middleware or filters — expect consistent ErrorResponse/problem+json shape.
// No controller refactor until TAIND-17 unblocked; current BadRequest/Ok behavior unchanged.

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly InMemoryAuthService _auth;
    private readonly LoggingService _log;

    public AuthController(InMemoryAuthService auth, LoggingService log)
    {
        _auth = auth;
        _log = log;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        // TAIND-17: Future — delegate error shaping to centralized pipeline; keep explicit returns for now.
        if (request is null)
        {
            _log.Log("Login rejected: missing body");
            return BadRequest(new { message = "Request body is required." });
        }

        if (!_auth.TryLogin(request.Username, request.Password, out var response) || response is null)
        {
            _log.Log($"Login rejected: empty credentials (user '{request.Username}')");
            return BadRequest(new { message = "Username and password are required." });
        }

        _log.Log($"Login succeeded for '{response.User.Username}'");
        return Ok(response);
    }
}
