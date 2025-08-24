using Application.Abstractions;
using Infrastructure.InMemory;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Grafana.Loki;
using WebApi.Endpoints;
using WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ------------ Serilog (Loki) ------------
var lokiUrl = Environment.GetEnvironmentVariable("LOKI_URL") ?? "http://localhost:3100";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProcessId()
    .WriteTo.Console()
    .WriteTo.GrafanaLoki(
        lokiUrl,
        labels: new[]
        {
            new LokiLabel { Key = "app", Value = "clean-loki-demo" },
            new LokiLabel { Key = "env", Value = builder.Environment.EnvironmentName }
        })
    .CreateLogger();

builder.Host.UseSerilog();

// ------------ DI ------------
builder.Services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------------ App ------------
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseMiddleware<RequestContextMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () =>
{
    Log.Information("Root hit at {Now}", DateTimeOffset.UtcNow);
    return Results.Ok(new { service = "CleanLokiDemo", status = "ok" });
});

app.MapTodos();

app.Run();