namespace SimpleWebSocketApp.Models;

/// <summary>
/// Represents a WebSocket message with type and payload
/// </summary>
public class WebSocketMessage
{
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Sender { get; set; }
}

/// <summary>
/// Message types supported by the WebSocket server
/// </summary>
public static class MessageType
{
    public const string Connect = "connect";
    public const string Disconnect = "disconnect";
    public const string Broadcast = "broadcast";
    public const string DirectMessage = "direct_message";
    public const string UserList = "user_list";
    public const string Error = "error";
    public const string Ping = "ping";
    public const string Pong = "pong";
}
