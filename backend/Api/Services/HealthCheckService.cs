namespace ThinkAINative.Api.Services;

public class HealthCheckService
{
    public HealthStatus GetStatus() => new("ok", DateTime.UtcNow);
}

public record HealthStatus(string Status, DateTime Timestamp);
