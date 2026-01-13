using System.Collections.Concurrent;
using System.Net.WebSockets;
using SimpleWebSocketApp.Models;

namespace SimpleWebSocketApp.Services;

/// <summary>
/// Thread-safe WebSocket connection manager
/// </summary>
public class WebSocketConnectionManager : IWebSocketConnectionManager
{
    private readonly ConcurrentDictionary<string, ClientConnection> _connections = new();
    private readonly ILogger<WebSocketConnectionManager> _logger;

    public WebSocketConnectionManager(ILogger<WebSocketConnectionManager> logger)
    {
        _logger = logger;
    }

    public ClientConnection AddConnection(WebSocket webSocket)
    {
        var connection = new ClientConnection(webSocket);

        if (_connections.TryAdd(connection.Id, connection))
        {
            _logger.LogInformation(
                "Client connected: {ConnectionId} at {ConnectedAt}",
                connection.Id,
                connection.ConnectedAt);
            return connection;
        }

        throw new InvalidOperationException($"Failed to add connection: {connection.Id}");
    }

    public async Task RemoveConnectionAsync(string connectionId)
    {
        if (_connections.TryRemove(connectionId, out var connection))
        {
            _logger.LogInformation(
                "Client disconnected: {ConnectionId}, Duration: {Duration}",
                connectionId,
                DateTime.UtcNow - connection.ConnectedAt);

            if (connection.WebSocket.State == WebSocketState.Open)
            {
                await connection.WebSocket.CloseAsync(
                    WebSocketCloseStatus.NormalClosure,
                    "Connection closed",
                    CancellationToken.None);
            }

            connection.WebSocket.Dispose();
        }
    }

    public ClientConnection? GetConnection(string connectionId)
    {
        _connections.TryGetValue(connectionId, out var connection);
        return connection;
    }

    public IEnumerable<ClientConnection> GetAllConnections()
    {
        return _connections.Values;
    }

    public void SetUsername(string connectionId, string username)
    {
        if (_connections.TryGetValue(connectionId, out var connection))
        {
            connection.Username = username;
            _logger.LogInformation(
                "Username set for {ConnectionId}: {Username}",
                connectionId,
                username);
        }
    }

    public void UpdateActivity(string connectionId)
    {
        if (_connections.TryGetValue(connectionId, out var connection))
        {
            connection.LastActivity = DateTime.UtcNow;
        }
    }

    public int GetConnectionCount()
    {
        return _connections.Count;
    }
}
