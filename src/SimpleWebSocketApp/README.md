# Simple WebSocket Application

Real-time WebSocket server built with ASP.NET Core 10.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## How to Run

```bash
# 1. Navigate to project directory
cd src/SimpleWebSocketApp

# 2. Run the application
dotnet run
```

The server will start on http://localhost:5000

## Access Points

- Test Client: http://localhost:5000/client.html
- Health Check: http://localhost:5000/health
- Statistics: http://localhost:5000/api/stats
- WebSocket: ws://localhost:5000/ws

## Testing

**Using the web client (recommended):**
1. Open multiple tabs
2. Open http://localhost:5000/client.html in your browser
3. Click "Connect"
4. Send messages and see real-time communication

**Using cURL:**
```bash
# Check server health
curl http://localhost:5000/health

# View connection statistics
curl http://localhost:5000/api/stats
```
