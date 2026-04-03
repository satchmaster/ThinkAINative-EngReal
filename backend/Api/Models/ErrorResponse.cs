namespace ThinkAINative.Api.Models;

/// <summary>
/// TAIND-17 — Error handling standardization (BLOCKED).
/// Placeholder shape for a future normalized API error contract (e.g. code, message, correlation id).
/// </summary>
/// <remarks>
/// STATUS: BLOCKED — pending architectural decisions on error codes, localization, and ProblemDetails vs custom JSON.
/// Dependencies (cross-cutting logging, security redaction) must be resolved before this becomes the canonical response type.
/// Do not treat this model as active contract until TAIND-17 is unblocked and implemented end-to-end.
/// </remarks>
public class ErrorResponse
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? TraceId { get; set; }
}
