using System.Net.WebSockets;
using SimpleWebSocketApp.Handlers;

namespace SimpleWebSocketApp.Middleware;

/// <summary>
/// Middleware to handle WebSocket upgrade requests
/// </summary>
public class WebSocketMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WebSocketMiddleware> _logger;

    public WebSocketMiddleware(RequestDelegate next, ILogger<WebSocketMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, WebSocketHandler handler)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            await _next(context);
            return;
        }

        _logger.LogInformation(
            "WebSocket connection request from {RemoteIp}",
            context.Connection.RemoteIpAddress);

        var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        await handler.HandleConnectionAsync(webSocket, context.RequestAborted);
    }
}
