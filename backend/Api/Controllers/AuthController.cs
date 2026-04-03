using Microsoft.AspNetCore.Mvc;
using ThinkAINative.Api.Models;
using ThinkAINative.Api.Services;

namespace ThinkAINative.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly InMemoryAuthService _auth;

    public AuthController(InMemoryAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest? request)
    {
        if (request is null)
        {
            return BadRequest(new { message = "Request body is required." });
        }

        if (!_auth.TryLogin(request.Username, request.Password, out var response) || response is null)
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        return Ok(response);
    }
}
