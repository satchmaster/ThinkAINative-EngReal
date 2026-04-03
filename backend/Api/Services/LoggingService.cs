namespace ThinkAINative.Api.Services;

/// <summary>
/// Demo logging: writes to the process console (visible when running <c>dotnet run</c>).
/// </summary>
public class LoggingService
{
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}Z] {message}");
    }
}
