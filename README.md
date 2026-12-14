# Custom ADO.NET Data Service with Caching and Web API Endpoints

A .NET 8 ASP.NET Core Web API sample using ADO.NET (`Microsoft.Data.SqlClient`) with SQL Server and `IMemoryCache`.

## Features
- Parameterized ADO.NET CRUD operations.
- REST endpoints to list, retrieve, create, update, and delete products.
- Five-minute in-memory caching for list and item reads.
- Cache invalidation after successful writes.
- Async database access, cancellation tokens, validation, and Swagger in Development.

## Requirements
- .NET 8 SDK
- SQL Server (LocalDB, Express, Developer, or a reachable instance)

## Setup
1. Update `ConnectionStrings:DefaultConnection` in `appsettings.json`.
2. Execute `Database/schema.sql` in SQL Server Management Studio or Azure Data Studio.
3. From this folder run:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Open the Swagger URL printed by the app (typically `/swagger`) in Development.

## Endpoints

Base route: `/api/products`

| Method | Route | Description |
|---|---|---|
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` | Get one product |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

POST/PUT JSON body:
```json
{ "name": "Wireless keyboard", "price": 1499.00 }
```

## Cache behavior
Keys are `products:all` and `products:{id}`. Entries expire after five minutes. Successful create/update/delete operations evict the list and affected item entries. `IMemoryCache` is process-local; for multi-instance deployments use a distributed cache (such as Redis) and shared invalidation.

## Production considerations
This is a starter sample. Add authentication/authorization, paging, centralized exception handling, health checks, and secure secret management before public deployment.
