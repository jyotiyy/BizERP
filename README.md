# BizERP — Full-Stack Business ERP

BizERP is a Clean Architecture-style ERP built with ASP.NET Core 8, EF Core/SQL Server, JWT, React/TypeScript/Vite, Tailwind CSS, Axios and Recharts.

## Prerequisites
- .NET 8 SDK
- Node.js 20+
- SQL Server Developer/Express (or LocalDB)
- SQL Server Management Studio (SSMS)
- Optional: `dotnet-ef`

## Backend
```powershell
cd backend\BizERP.Api
dotnet restore
dotnet build
dotnet tool install --global dotnet-ef   # once, if needed
dotnet ef database update
dotnet run
```
Default API/Swagger is `https://localhost:7000/swagger` when HTTPS is configured by the local launch profile. The default frontend API URL is `https://localhost:7000/api`.

Connection string in `backend/BizERP.Api/appsettings.json`:
`Server=localhost;Database=BizERPDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
For SQL Express use `Server=.\\SQLEXPRESS;...`; for LocalDB use `Server=(localdb)\\MSSQLLocalDB;...`.

## SQL Server / SSMS
1. Install SQL Server Developer or Express.
2. Install SSMS.
3. Open SSMS → Database Engine → Windows Authentication.
4. Connect to `localhost`, `localhost\\SQLEXPRESS`, or `(localdb)\\MSSQLLocalDB` as appropriate.
5. Run `database/scripts/CreateDatabase.sql` if you want to create the schema directly.
6. Start the API. Its startup seeder creates roles/users/sample data after the schema is available.
7. Refresh Databases → BizERPDb → Tables.

## Frontend
```powershell
cd frontend\bizerp-web
npm install
npm run dev
```
Open `http://localhost:5173`.

## Development logins — DEVELOPMENT ONLY
All seeded accounts use password `BizERP@123`:
- admin@bizerp.com — Admin
- manager@bizerp.com — Manager
- sales@bizerp.com — Sales
- procurement@bizerp.com — Procurement
- inventory@bizerp.com — Inventory
- employee@bizerp.com — Employee

Passwords are PBKDF2-hashed before storage.

## Architecture
React → Axios → ASP.NET Core Web API → Application/Domain → Infrastructure/EF Core → SQL Server.
See `docs/ARCHITECTURE.md`.

## Verification status
This package was created in an environment without the .NET SDK or SQL Server executable, so backend compilation, EF migration generation, SQL Server integration and end-to-end API/database execution could not be run here. Node/npm are available and the frontend build was attempted as part of packaging; see the final report for exact status.
