namespace ThinkAINative.Api.Middleware;

/// <summary>
/// TAIND-17 — Centralized exception-to-response mapping (BLOCKED). Skeleton only.
/// </summary>
/// <remarks>
/// STATUS: BLOCKED — intentionally NOT registered in the HTTP pipeline (see Program.cs); zero runtime impact today.
/// Pending: exception taxonomy, mapping to <see cref="ThinkAINative.Api.Models.ErrorResponse"/> or RFC 7807 ProblemDetails,
/// and alignment with frontend/WPF consumers. Dependencies must be resolved before wiring <c>app.UseMiddleware&lt;ErrorHandlingMiddleware&gt;()</c>.
/// </remarks>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // TAIND-17: When unblocked, wrap _next with try/catch and normalize errors. For now, pass-through only.
        await _next(context);
    }
}
