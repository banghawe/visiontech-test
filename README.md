# VisionTech Technical Assessment

This repository contains two demonstration projects built with ASP.NET Core 10.

## Projects

### 1. Simple REST API
Product management REST API with PostgreSQL database integration.

### 2. Simple WebSocket Application
Real-time WebSocket server for bidirectional communication.


## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/) or Docker (for REST API only)
- [Entity Framework Core Tools](https://docs.microsoft.com/en-us/ef/core/cli/dotnet) (for REST API only): `dotnet tool install --global dotnet-ef`

## How to Run

### Run REST API

```bash
# 1. Navigate to project
cd src/SimpleRestApi

# 2. Start PostgreSQL (if using Docker)
docker run --name postgres-dev -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16

# 3. Apply database migrations
dotnet ef database update

# 4. Run the application
dotnet run
```

Access the API:
- Swagger UI: https://localhost:5000/swagger
- API: http://localhost:5000/api/products

### Run WebSocket Server

```bash
# 1. Navigate to project
cd src/SimpleWebSocketApp

# 2. Run the application
dotnet run
```

Access the server:
- Test Client: http://localhost:5000/client.html
- Health Check: http://localhost:5000/health

### Run Both Projects Simultaneously

```bash
# Terminal 1 - REST API
cd src/SimpleRestApi
dotnet run

# Terminal 2 - WebSocket (on different ports)
cd src/SimpleWebSocketApp
dotnet run --urls "http://localhost:5002;https://localhost:5003"
```

## Testing

### Test REST API

```bash
# Get all products (paginated - default: page 1, 10 items)
curl http://localhost:5000/api/products

# Get products with custom pagination
curl "http://localhost:5000/api/products?page=1&pageSize=5"

# Create a product
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Test Product","description":"A test","price":99.99}'

# Or use Swagger UI at https://localhost:5000/swagger
```

### Test WebSocket Server

Open http://localhost:5000/client.html in your browser, click "Connect", and send messages.

## Common Commands

```bash
# Build projects
dotnet build src/SimpleRestApi
dotnet build src/SimpleWebSocketApp

# Clean build artifacts
dotnet clean
```

## Troubleshooting

**Port already in use:**
```bash
# Find and kill process using port 5000
lsof -i :5000
kill -9 <PID>

# Or use different port
dotnet run --urls "http://localhost:5002"
```

**Database connection fails (REST API):**
```bash
# Check PostgreSQL is running
docker ps | grep postgres
```

**WebSocket won't connect:**
```bash
# Verify server is running
curl http://localhost:5000/health
```
