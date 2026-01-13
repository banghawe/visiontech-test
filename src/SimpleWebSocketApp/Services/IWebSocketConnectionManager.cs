using System.Net.WebSockets;
using SimpleWebSocketApp.Models;

namespace SimpleWebSocketApp.Services;

/// <summary>
/// Interface for managing WebSocket client connections
/// </summary>
public interface IWebSocketConnectionManager
{
    /// <summary>
    /// Adds a new client connection
    /// </summary>
    ClientConnection AddConnection(WebSocket webSocket);

    /// <summary>
    /// Removes a client connection
    /// </summary>
    Task RemoveConnectionAsync(string connectionId);

    /// <summary>
    /// Gets a specific client connection
    /// </summary>
    ClientConnection? GetConnection(string connectionId);

    /// <summary>
    /// Gets all active connections
    /// </summary>
    IEnumerable<ClientConnection> GetAllConnections();

    /// <summary>
    /// Updates username for a connection
    /// </summary>
    void SetUsername(string connectionId, string username);

    /// <summary>
    /// Updates last activity timestamp
    /// </summary>
    void UpdateActivity(string connectionId);

    /// <summary>
    /// Gets total number of active connections
    /// </summary>
    int GetConnectionCount();
}
