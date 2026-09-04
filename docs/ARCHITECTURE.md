# Architecture

## Layers
- **Domain**: ERP entities and enums; no infrastructure dependencies.
- **Application**: DTOs, service contracts and transactional business services.
- **Infrastructure**: EF Core SQL Server context, authentication and seed initialization.
- **API**: HTTP controllers, JWT middleware/authentication, CORS, Swagger and global exception handling.
- **Frontend**: React routes/components/services and REST API client.

## Request flow
React page → Axios interceptor → JWT-authenticated controller → application service / EF Core → SQL Server.

Sales confirmation and purchase receiving use EF Core database transactions. Sales validate stock before decrementing it and create inventory transaction records. Purchase receiving increments stock and records purchase inventory transactions.

## Concurrency
The current implementation uses an EF Core transaction around stock-changing operations and validates stock inside that transaction. For high-contention production deployments, add SQL Server rowversion/concurrency tokens plus an atomic conditional update or serializable isolation strategy around inventory reservation/decrement.
