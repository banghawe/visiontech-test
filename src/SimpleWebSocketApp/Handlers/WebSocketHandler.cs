using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using SimpleWebSocketApp.Models;
using SimpleWebSocketApp.Services;

namespace SimpleWebSocketApp.Handlers;

/// <summary>
/// Handles WebSocket connection lifecycle and message processing
/// </summary>
public class WebSocketHandler
{
    private readonly IWebSocketConnectionManager _connectionManager;
    private readonly IWebSocketMessageHandler _messageHandler;
    private readonly ILogger<WebSocketHandler> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public WebSocketHandler(
        IWebSocketConnectionManager connectionManager,
        IWebSocketMessageHandler messageHandler,
        ILogger<WebSocketHandler> logger)
    {
        _connectionManager = connectionManager;
        _messageHandler = messageHandler;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    /// <summary>
    /// Handles a new WebSocket connection
    /// </summary>
    public async Task HandleConnectionAsync(WebSocket webSocket, CancellationToken cancellationToken)
    {
        var connection = _connectionManager.AddConnection(webSocket);

        try
        {
            await ReceiveMessagesAsync(connection, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Connection {ConnectionId} cancelled",
                connection.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error handling connection {ConnectionId}",
                connection.Id);
        }
        finally
        {
            var username = connection.Username ?? connection.Id.Substring(0, 8);

            // Remove the connection first
            await _connectionManager.RemoveConnectionAsync(connection.Id);

            // Broadcast disconnect message
            var disconnectMessage = new WebSocketMessage
            {
                Type = MessageType.Disconnect,
                Payload = $"User {username} disconnected",
                Timestamp = DateTime.UtcNow
            };

            await _messageHandler.BroadcastAsync(disconnectMessage, CancellationToken.None);

            // Broadcast updated user list to all remaining clients
            await _messageHandler.BroadcastUserListAsync(CancellationToken.None);
        }
    }

    private async Task ReceiveMessagesAsync(
        ClientConnection connection,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[1024 * 4];
        var messageBuffer = new List<byte>();

        while (connection.WebSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            WebSocketReceiveResult result;

            try
            {
                result = await connection.WebSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer),
                    cancellationToken);
            }
            catch (WebSocketException ex)
            {
                _logger.LogWarning(
                    ex,
                    "WebSocket error for connection {ConnectionId}",
                    connection.Id);
                break;
            }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                _logger.LogInformation(
                    "Close message received from {ConnectionId}",
                    connection.Id);
                break;
            }

            messageBuffer.AddRange(buffer.Take(result.Count));

            if (result.EndOfMessage)
            {
                await ProcessMessageAsync(connection, messageBuffer.ToArray(), cancellationToken);
                messageBuffer.Clear();
            }
        }
    }

    private async Task ProcessMessageAsync(
        ClientConnection connection,
        byte[] messageBytes,
        CancellationToken cancellationToken)
    {
        try
        {
            var messageText = Encoding.UTF8.GetString(messageBytes);
            _logger.LogDebug(
                "Received message from {ConnectionId}: {Message}",
                connection.Id,
                messageText);

            var message = JsonSerializer.Deserialize<WebSocketMessage>(messageText, _jsonOptions);

            if (message == null)
            {
                _logger.LogWarning(
                    "Failed to deserialize message from {ConnectionId}",
                    connection.Id);
                return;
            }

            await _messageHandler.HandleMessageAsync(connection.Id, message, cancellationToken);
        }
        catch (JsonException ex)
        {
            _logger.LogError(
                ex,
                "Invalid JSON from {ConnectionId}",
                connection.Id);

            var errorMessage = new WebSocketMessage
            {
                Type = MessageType.Error,
                Payload = "Invalid message format. Expected JSON.",
                Timestamp = DateTime.UtcNow
            };

            await _messageHandler.SendToClientAsync(connection.Id, errorMessage, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing message from {ConnectionId}",
                connection.Id);
        }
    }
}
