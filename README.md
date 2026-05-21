# Gov_Service_Request_Portal

Gov_Service_Request_Portal is a full stack government service request portal built for public portfolio and resume use. Citizens can submit requests, while agency staff can review the queue, filter records, update workflow status, resolve requests with notes, and view summary reporting.

## Why This Project Exists

This project demonstrates practical enterprise application patterns without relying on paid services or cloud setup. It highlights ASP.NET Core Web API development, C# service-layer business rules, EF Core data access, SQLite local persistence, REST APIs, React TypeScript UI work, validation, testing, and documentation suitable for an implementation consultant or enterprise software role.

## Tech Stack

| Area | Technology |
| --- | --- |
| Backend | ASP.NET Core Web API, C#, .NET 8 |
| Data | Entity Framework Core, SQLite |
| API docs | Swagger/OpenAPI |
| Frontend | React, TypeScript, Vite |
| Tests | xUnit, EF Core SQLite test databases |
| Tooling | .NET SDK, Node.js, npm, SQLite |

## Architecture Overview

The solution uses a clean layered structure:

- `src/Gov_Service_Request_Portal.Api` exposes controllers, Swagger, CORS, and HTTP endpoints.
- `src/Gov_Service_Request_Portal.Core` contains entities, enums, DTOs, interfaces, and shared result types.
- `src/Gov_Service_Request_Portal.Infrastructure` contains EF Core `DbContext`, migrations, seed data, and service implementations.
- `tests/Gov_Service_Request_Portal.Tests` covers service rules, filtering, seeded data, migrations, and reporting.
- `GovServicePortal.Client` contains the Vite React dashboard organized by `api`, `components`, `pages`, `types`, and `utils`.

See [docs/architecture.md](docs/architecture.md) for more detail.

## Features

- Citizen service request submission form with client-side validation.
- Request list with status, category, priority, and department filters.
- Request detail view with status, priority, citizen, department, resolution notes, and agency notes.
- Staff dashboard with summary metric cards and request queue.
- Staff-only workflow updates through the lightweight `X-User-Role: Staff` header.
- Business rules for valid status transitions and resolution notes.
- EF Core migration with deterministic mock/demo seed data.
- Summary reporting endpoint with grouped category and status totals.
- Swagger/OpenAPI for backend endpoint exploration.

## API Endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/health` | Basic API health check |
| GET | `/api/requests` | List service requests |
| GET | `/api/requests?status=Submitted&priority=High&department=MotorVehicles` | List filtered service requests |
| GET | `/api/requests/{id}` | Get one service request |
| POST | `/api/requests` | Create a service request |
| PUT | `/api/requests/{id}` | Update request details |
| PATCH | `/api/requests/{id}/status` | Staff workflow status update |
| DELETE | `/api/requests/{id}` | Delete a service request |
| GET | `/api/reports/summary` | Request summary metrics and grouped counts |

See [docs/api.md](docs/api.md) for example request and response bodies.

## Local Setup

Prerequisites:

- .NET 8 SDK
- Node.js and npm
- SQLite support through EF Core packages

Restore backend tools and packages:

```powershell
dotnet tool restore
dotnet restore Gov_Service_Request_Portal.sln
```

Install frontend packages:

```powershell
cd GovServicePortal.Client
npm install
```

## Backend Commands

Run the API:

```powershell
dotnet run --project src\Gov_Service_Request_Portal.Api\Gov_Service_Request_Portal.Api.csproj
```

The development profile uses `http://localhost:5157`. Swagger is available at `/swagger` when the API is running in development.

Build the solution:

```powershell
dotnet build Gov_Service_Request_Portal.sln --no-restore
```

## Frontend Commands

Run the React dashboard:

```powershell
cd GovServicePortal.Client
npm run dev
```

Build the frontend:

```powershell
cd GovServicePortal.Client
npm run build
```

The frontend reads the API URL from `VITE_API_BASE_URL`. The committed `.env.example` contains only a safe placeholder:

```text
VITE_API_BASE_URL=http://localhost:5157
```

Create a local `.env` only if you need to override the default. Real `.env` files are ignored and should not be committed.

## Test Commands

Run backend tests:

```powershell
dotnet test Gov_Service_Request_Portal.sln --no-build
```

The tests use temporary or in-memory SQLite databases and do not require SQL Server.

## Database And Migrations

SQLite is used locally to keep the project free and portable. EF Core keeps the data access layer provider-friendly so the app can move to SQL Server later with configuration and provider changes.

Apply migrations and create the local database:

```powershell
dotnet tool run dotnet-ef database update --project src\Gov_Service_Request_Portal.Infrastructure\Gov_Service_Request_Portal.Infrastructure.csproj --startup-project src\Gov_Service_Request_Portal.Api\Gov_Service_Request_Portal.Api.csproj
```

Local database files such as `Gov_Service_Request_Portal.db`, `*.db-shm`, and `*.db-wal` are ignored and should not be committed.

## Seed Data

The initial migration seeds deterministic mock/demo data:

- 5 fictional citizens
- 5 request categories
- 15 service requests
- 7 agency notes

All names, emails, phone numbers, addresses, request descriptions, and notes are fictional demo values.

## Safety Notes

- No secrets are required to build, run, test, or review this project.
- No API keys, tokens, passwords, private certificates, paid services, hosted dependencies, analytics tools, or external APIs are used.
- The app runs locally with only the .NET SDK, Node.js, npm, and SQLite.
- All data is mock/demo data and safe for public portfolio use.
- Future secret configuration should use environment variables, never committed settings files.

## Screenshots

Add screenshots after running the project locally:

- `docs/screenshots/staff-dashboard.png` - Staff dashboard and summary metrics
- `docs/screenshots/request-submission.png` - Citizen request submission form
- `docs/screenshots/request-list.png` - Request list with filters
- `docs/screenshots/request-detail.png` - Request detail and agency notes

## Resume Bullets

- Built a full stack government service request portal using ASP.NET Core, C#, React, TypeScript, and SQLite with validated REST API workflows.
- Designed relational data models and EF Core queries for citizen requests, agency notes, status tracking, filtering, and reporting.
- Implemented staff dashboard functionality for request filtering, status updates, resolution rules, and summary metrics.
- Improved backend reliability with xUnit tests covering CRUD workflows, filtering logic, seeded data, reporting, and business rule enforcement.

## Future Improvements

- Replace the demo `X-User-Role: Staff` header with ASP.NET Core Identity and policy-based authorization.
- Add pagination and sorting for larger request queues.
- Add agency note creation from the staff dashboard.
- Add SQL Server configuration for production-style deployments.
- Add CI checks for build, test, frontend build, and safety scanning.
