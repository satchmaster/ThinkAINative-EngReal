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

app.UseCors();
app.MapControllers();

app.Run();
