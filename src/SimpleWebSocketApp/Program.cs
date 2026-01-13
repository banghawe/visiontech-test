using Microsoft.AspNetCore.Hosting.Server;
using SimpleWebSocketApp.Handlers;
using SimpleWebSocketApp.Middleware;
using SimpleWebSocketApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Kestrel will use default ports (5000/5001) or ports specified via --urls parameter
// Example: dotnet run --urls "http://localhost:5002;https://localhost:5003"

// Add services
builder.Services.AddSingleton<IWebSocketConnectionManager, WebSocketConnectionManager>();
builder.Services.AddSingleton<IWebSocketMessageHandler, WebSocketMessageHandler>();
builder.Services.AddTransient<WebSocketHandler>();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("websocket_server", () =>
    {
        return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("WebSocket server is running");
    });

// Add CORS for web clients
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

if (builder.Environment.IsDevelopment())
{
    builder.Logging.SetMinimumLevel(LogLevel.Debug);
}
else
{
    builder.Logging.SetMinimumLevel(LogLevel.Information);
}

var app = builder.Build();

// Configure middleware pipeline
app.UseRouting();
app.UseCors();

// Enable WebSocket support
var webSocketOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
};

app.UseWebSockets(webSocketOptions);

// Use custom WebSocket middleware
app.UseMiddleware<WebSocketMiddleware>();

// Serve static files (test client)
app.UseDefaultFiles();
app.UseStaticFiles();

// Health check endpoint
app.MapHealthChecks("/health");

// API endpoints
app.MapGet("/", () =>
{
    var html = @"<!DOCTYPE html>
<html>
<head>
    <title>WebSocket Server</title>
    <style>
        body { font-family: Arial, sans-serif; max-width: 800px; margin: 50px auto; padding: 20px; }
        h1 { color: #333; }
        .endpoint { background: #f4f4f4; padding: 10px; margin: 10px 0; border-radius: 5px; }
        code { background: #e0e0e0; padding: 2px 6px; border-radius: 3px; }
    </style>
</head>
<body>
    <h1>🚀 WebSocket Server Running</h1>
    <p>This is a simple WebSocket server built with ASP.NET Core.</p>

    <h2>Endpoints</h2>
    <div class=""endpoint"">
        <strong>WebSocket:</strong> <code>ws://localhost:5000/ws</code> or <code>wss://localhost:5001/ws</code>
    </div>
    <div class=""endpoint"">
        <strong>Health Check:</strong> <code>GET /health</code>
    </div>
    <div class=""endpoint"">
        <strong>Connection Stats:</strong> <code>GET /api/stats</code>
    </div>
    <div class=""endpoint"">
        <strong>Test Client:</strong> <a href=""/client.html"">Open WebSocket Client</a>
    </div>

    <h2>Message Types</h2>
    <ul>
        <li><code>connect</code> - Identify yourself with a username</li>
        <li><code>broadcast</code> - Send message to all connected clients</li>
    </ul>

    <h2>Example Message</h2>
    <pre><code>{
  ""type"": ""broadcast"",
  ""payload"": ""Hello, everyone!"",
  ""timestamp"": ""2024-01-13T10:00:00Z""
}</code></pre>
</body>
</html>";
    return Results.Content(html, "text/html");
});

app.MapGet("/api/stats", (IWebSocketConnectionManager connectionManager) =>
{
    var connections = connectionManager.GetAllConnections();
    return Results.Ok(new
    {
        totalConnections = connectionManager.GetConnectionCount(),
        connections = connections.Select(c => new
        {
            id = c.Id,
            username = c.Username ?? "Anonymous",
            connectedAt = c.ConnectedAt,
            lastActivity = c.LastActivity,
            duration = DateTime.UtcNow - c.ConnectedAt
        })
    });
});

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Starting WebSocket server...");

// Log the actual configured URLs
app.Lifetime.ApplicationStarted.Register(() =>
{
    var addresses = app.Services.GetRequiredService<IServer>()
        .Features.Get<Microsoft.AspNetCore.Hosting.Server.Features.IServerAddressesFeature>()?.Addresses;

    if (addresses != null && addresses.Any())
    {
        foreach (var address in addresses)
        {
            var wsAddress = address.Replace("http://", "ws://").Replace("https://", "wss://");
            logger.LogInformation("WebSocket endpoint: {Address}/ws", wsAddress);
            logger.LogInformation("Health check: {Address}/health", address);
            logger.LogInformation("Stats API: {Address}/api/stats", address);
            logger.LogInformation("Test Client: {Address}/client.html", address);
        }
    }
});

app.Run();
