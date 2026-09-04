# Setup

1. Install .NET 8 SDK, Node.js 20+, SQL Server and SSMS.
2. Configure the SQL Server instance in `appsettings.json`.
3. Create `BizERPDb` with `database/scripts/CreateDatabase.sql`, or use EF Core migrations in a .NET-enabled environment.
4. Run the API. The seed initializer creates development users and sample master data.
5. Run the React app with Vite.
6. Sign in using the development credentials in the root README.
7. Use Swagger to exercise the API.

Do not use the documented development JWT key/passwords in production. Put secrets in environment variables or .NET user-secrets.
