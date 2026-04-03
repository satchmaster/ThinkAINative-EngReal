using Microsoft.AspNetCore.Mvc;
using ThinkAINative.Api.Models;
using ThinkAINative.Api.Services;

namespace ThinkAINative.Api.Controllers;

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
