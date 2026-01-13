using System.Net.WebSockets;

namespace SimpleWebSocketApp.Models;

/// <summary>
/// Represents a connected WebSocket client with metadata
/// </summary>
public class ClientConnection
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public WebSocket WebSocket { get; init; }
    public string? Username { get; set; }
    public DateTime ConnectedAt { get; init; } = DateTime.UtcNow;
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;

    public ClientConnection(WebSocket webSocket)
    {
        WebSocket = webSocket;
    }
}
