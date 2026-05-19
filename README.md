# PaymentsCRUD

PaymentsCRUD is a .NET 10 Web API for managing orders, inventory, and payments with a clean, production-minded structure.

It is designed as a small but realistic CRUD-style backend that demonstrates:
- API-layer request validation with FluentValidation
- explicit service outcomes with `Result<T>`
- centralized exception handling
- Swagger/OpenAPI documentation for development
- Entity Framework Core with SQL Server
- modular code organization by feature area

## What it does

The application exposes endpoints for working with orders and their related inventory/payment operations.

Current behavior includes:
- creating orders
- fetching orders by public identifier
- updating inventory quantities
- storing payment records
- returning structured HTTP responses for expected failures

## Technology stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- FluentValidation
- Swagger / OpenAPI via Swashbuckle
- xUnit for tests

## Architecture overview

The solution follows a feature-oriented structure with clear separation of concerns:

- `src/Api`
  - controllers
  - middleware
  - API response mapping helpers
- `src/Modules`
  - business features grouped by domain:
    - Orders
    - Inventory
    - Payments
- `src/Shared`
  - common enums
  - reusable result types
  - infrastructure helpers
  - shared exceptions

This structure keeps the API, business logic, and persistence details separated while still remaining easy to navigate.

## Production-oriented decisions used here

Several choices in this solution are suitable for production-style code:

### 1. FluentValidation at the API boundary
Request DTOs are validated before business logic runs. This keeps invalid input out of the service layer and avoids duplicating validation rules in multiple places.

### 2. `Result<T>` for expected failures
Business operations that can fail as part of normal flow use explicit results instead of throwing validation-style exceptions. This makes the control flow clearer and easier to reason about.

### 3. Centralized exception handling
Unexpected errors are handled through middleware, which produces consistent API responses and keeps controllers thin.

### 4. Swagger only in development
Swagger UI is available in development and hosted under `/swagger`, which keeps it out of the application root and avoids exposing it unnecessarily in production-like environments.

### 5. Dependency injection everywhere
Services, DbContexts, and infrastructure components are registered through DI, which supports testability and clean composition.

### 6. Nullable reference types enabled
The project uses nullable reference types, which helps reduce null-related defects.

## Notes on current design

The solution is intentionally kept small, but there are still tradeoffs worth noting:

- The current order workflow uses transaction orchestration across multiple DbContexts.
- That is acceptable for a sample or early-stage solution, but for larger production systems it would be better to revisit the design and consider a more robust approach such as a single unit of work, a saga, or an outbox pattern.
- The `Result<T>` abstraction is lightweight and practical, but it can be expanded later with richer error metadata if the application grows.

## API documentation

Swagger/OpenAPI is available when the app runs in development mode.

- Swagger UI: `/swagger`
- OpenAPI JSON: `/swagger/v1/swagger.json`

## API versioning

This solution uses URL segment versioning.

Current routes follow the pattern:

- `POST /api/v1/orders`
- `GET /api/v1/orders/{publicId}`

Versioning is configured so the API can evolve safely over time without breaking existing clients.

Versioning choices used here:

- default API version: `1.0`
- version read from the URL path
- Swagger documents generated per API version
- stable v1 contract for current clients

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server instance
- Visual Studio 2026 or compatible tooling

### Configuration

The application expects a `DefaultConnection` connection string in configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PaymentsCRUD;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

For local development, place this in `appsettings.Development.json` or use user secrets.

### Run the application

```powershell
dotnet restore
dotnet build
dotnet run --project PaymentsCRUD
```

### Run tests

```powershell
dotnet test
```

## Solution structure

```text
PaymentsCRUD/
+-- PaymentsCRUD.slnx
+-- PaymentsCRUD/
¦   +-- Program.cs
¦   +-- src/
¦   ¦   +-- Api/
¦   ¦   +-- Modules/
¦   ¦   +-- Shared/
¦   +-- appsettings.json
¦   +-- appsettings.Development.json
+-- PaymentsCRUD.Tests/
```

## Example request flow

1. A request enters the API controller.
2. FluentValidation validates the request DTO.
3. The request route includes the API version.
4. The controller calls the appropriate service.
5. The service returns a `Result` or `Result<T>`.
6. The controller converts that result into the correct HTTP response.
7. Unexpected errors are handled by the exception middleware.

## Why this structure is useful

This solution is a good foundation for production work because it:

- keeps validation consistent
- avoids mixing exceptions with expected business failures
- keeps controllers lightweight
- separates infrastructure from business code
- supports testing and future growth

## Future improvements

If this solution grows, the next improvements would likely be:

- richer `Result<T>` metadata
- API versioning
- better transaction boundaries for cross-module workflows
- integration tests for the API layer
- audit logging for order lifecycle events

## License

No license has been specified yet.
