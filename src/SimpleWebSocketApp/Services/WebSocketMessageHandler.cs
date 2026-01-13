using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using SimpleWebSocketApp.Models;

namespace SimpleWebSocketApp.Services;

/// <summary>
/// Handles WebSocket message routing and processing
/// </summary>
public class WebSocketMessageHandler : IWebSocketMessageHandler
{
    private readonly IWebSocketConnectionManager _connectionManager;
    private readonly ILogger<WebSocketMessageHandler> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public WebSocketMessageHandler(
        IWebSocketConnectionManager connectionManager,
        ILogger<WebSocketMessageHandler> logger)
    {
        _connectionManager = connectionManager;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    public async Task HandleMessageAsync(
        string connectionId,
        WebSocketMessage message,
        CancellationToken cancellationToken)
    {
        _connectionManager.UpdateActivity(connectionId);

        _logger.LogInformation(
            "Handling message type: {MessageType} from {ConnectionId}",
            message.Type,
            connectionId);

        try
        {
            switch (message.Type)
            {
                case MessageType.Connect:
                    await HandleConnectAsync(connectionId, message, cancellationToken);
                    break;

                case MessageType.Broadcast:
                    await HandleBroadcastAsync(connectionId, message, cancellationToken);
                    break;

                default:
                    _logger.LogWarning(
                        "Unknown message type: {MessageType} from {ConnectionId}",
                        message.Type,
                        connectionId);
                    await SendErrorAsync(connectionId, "Unknown message type", cancellationToken);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling message from {ConnectionId}", connectionId);
            await SendErrorAsync(connectionId, "Failed to process message", cancellationToken);
        }
    }

    public async Task BroadcastAsync(WebSocketMessage message, CancellationToken cancellationToken)
    {
        var connections = _connectionManager.GetAllConnections().ToList();

        _logger.LogInformation(
            "Broadcasting message to {Count} clients",
            connections.Count);

        var tasks = connections.Select(conn =>
            SendToClientAsync(conn.Id, message, cancellationToken));

        await Task.WhenAll(tasks);
    }

    private async Task BroadcastToOthersAsync(
        string excludeConnectionId,
        WebSocketMessage message,
        CancellationToken cancellationToken)
    {
        var connections = _connectionManager.GetAllConnections()
            .Where(c => c.Id != excludeConnectionId)
            .ToList();

        _logger.LogInformation(
            "Broadcasting message to {Count} clients (excluding sender)",
            connections.Count);

        var tasks = connections.Select(conn =>
            SendToClientAsync(conn.Id, message, cancellationToken));

        await Task.WhenAll(tasks);
    }

    public async Task SendToClientAsync(
        string connectionId,
        WebSocketMessage message,
        CancellationToken cancellationToken)
    {
        var connection = _connectionManager.GetConnection(connectionId);
        if (connection?.WebSocket.State != WebSocketState.Open)
        {
            _logger.LogWarning(
                "Cannot send to {ConnectionId}: WebSocket not open",
                connectionId);
            return;
        }

        try
        {
            var json = JsonSerializer.Serialize(message, _jsonOptions);
            var bytes = Encoding.UTF8.GetBytes(json);
            var buffer = new ArraySegment<byte>(bytes);

            await connection.WebSocket.SendAsync(
                buffer,
                WebSocketMessageType.Text,
                endOfMessage: true,
                cancellationToken);

            _logger.LogDebug(
                "Sent message type {MessageType} to {ConnectionId}",
                message.Type,
                connectionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send message to {ConnectionId}",
                connectionId);
        }
    }

    private async Task HandleConnectAsync(
        string connectionId,
        WebSocketMessage message,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(message.Payload))
        {
            _connectionManager.SetUsername(connectionId, message.Payload);
        }

        var welcomeMessage = new WebSocketMessage
        {
            Type = MessageType.Connect,
            Payload = $"Welcome! Your connection ID is: {connectionId}",
            Timestamp = DateTime.UtcNow
        };

        await SendToClientAsync(connectionId, welcomeMessage, cancellationToken);

        await BroadcastUserListAsync(cancellationToken);
    }

    private async Task HandleBroadcastAsync(
        string connectionId,
        WebSocketMessage message,
        CancellationToken cancellationToken)
    {
        var connection = _connectionManager.GetConnection(connectionId);
        var username = connection?.Username ?? connectionId.Substring(0, 8);

        var broadcastMessage = new WebSocketMessage
        {
            Type = MessageType.Broadcast,
            Payload = message.Payload,
            Sender = username,
            Timestamp = DateTime.UtcNow
        };

        // Only broadcast to others, not back to sender
        await BroadcastToOthersAsync(connectionId, broadcastMessage, cancellationToken);
    }

    private async Task SendErrorAsync(
        string connectionId,
        string errorMessage,
        CancellationToken cancellationToken)
    {
        var errorResponse = new WebSocketMessage
        {
            Type = MessageType.Error,
            Payload = errorMessage,
            Timestamp = DateTime.UtcNow
        };

        await SendToClientAsync(connectionId, errorResponse, cancellationToken);
    }

    public async Task BroadcastUserListAsync(CancellationToken cancellationToken)
    {
        var connections = _connectionManager.GetAllConnections();
        var userList = connections.Select(c => new
        {
            id = c.Id,
            username = c.Username ?? c.Id.Substring(0, 8),
            connectedAt = c.ConnectedAt
        });

        var userListMessage = new WebSocketMessage
        {
            Type = MessageType.UserList,
            Payload = JsonSerializer.Serialize(userList, _jsonOptions),
            Timestamp = DateTime.UtcNow
        };

        await BroadcastAsync(userListMessage, cancellationToken);
    }
}
