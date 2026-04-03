using ThinkAINative.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<LoggingService>();
builder.Services.AddSingleton<HealthCheckService>();
builder.Services.AddSingleton<InMemoryAuthService>();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// TAIND-17 (BLOCKED): ErrorHandlingMiddleware exists under Middleware/ but is NOT added to the pipeline.
// Centralized error handling is blocked pending architectural decisions; wiring it would change runtime behavior.
// Dependencies (error contract, logging correlation, client mapping) must be resolved before: app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseCors();
app.MapControllers();

app.Run();
