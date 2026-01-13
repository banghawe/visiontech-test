using SimpleWebSocketApp.Models;

namespace SimpleWebSocketApp.Services;

/// <summary>
/// Interface for handling WebSocket messages
/// </summary>
public interface IWebSocketMessageHandler
{
    /// <summary>
    /// Processes incoming message from a client
    /// </summary>
    Task HandleMessageAsync(string connectionId, WebSocketMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Broadcasts a message to all connected clients
    /// </summary>
    Task BroadcastAsync(WebSocketMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Sends a message to a specific client
    /// </summary>
    Task SendToClientAsync(string connectionId, WebSocketMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Broadcasts the current user list to all connected clients
    /// </summary>
    Task BroadcastUserListAsync(CancellationToken cancellationToken);
}
