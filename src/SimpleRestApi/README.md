# Simple REST API

Product management REST API with PostgreSQL database integration.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/download/) or Docker
- [Entity Framework Core Tools](https://docs.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

## How to Run

```bash
# 1. Navigate to project directory
cd src/SimpleRestApi

# 2. Start PostgreSQL (if using Docker)
docker run --name postgres-dev -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16

# 3. Apply database migrations
dotnet ef database update

# 4. Run the application
dotnet run
```

The API will start on http://localhost:5000

## Access Points

- Swagger UI: https://localhost:5000/swagger
- API Base: http://localhost:5000/api/products
- Health Check: http://localhost:5000/health

## Testing

**Using Swagger (recommended):**
1. Open https://localhost:5000/swagger in your browser
2. Try the available endpoints

**Using cURL:**
```bash
# Get all products (first page, 10 items per page - default)
curl http://localhost:5000/api/products

# Get products with pagination
curl "http://localhost:5000/api/products?page=1&pageSize=5"

# Get second page
curl "http://localhost:5000/api/products?page=2&pageSize=10"

# Get a specific product
curl http://localhost:5000/api/products/1

# Create a product
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Test Product","description":"A test product","price":99.99}'

# Update a product
curl -X PUT http://localhost:5000/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"Updated Product","description":"Updated description","price":149.99}'

# Delete a product
curl -X DELETE http://localhost:5000/api/products/1
```
