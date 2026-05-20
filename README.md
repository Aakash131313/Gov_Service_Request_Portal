# Gov_Service_Request_Portal

Gov_Service_Request_Portal is a portfolio-focused full stack government service request portal. Citizens submit service requests, and agency staff can review, update, and resolve them through a clean enterprise-style workflow.

## Phase Status

Phase 4 adds a Vite React TypeScript frontend dashboard connected to the ASP.NET Core REST API.

## Public Repository Safety

This project is designed to be safe for public portfolio use.

- No secrets are required to build or run the project locally.
- No API keys, tokens, passwords, private certificates, or paid services are used.
- SQLite is used for local development through EF Core to keep the project free and portable.
- Seed data is fictional mock/demo data only.
- Environment variables should be used for any future secret configuration.

## Approved Local Stack

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQLite
- Swagger/OpenAPI
- xUnit
- React
- TypeScript
- Vite

## Current API Endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/health` | Basic service health check |
| GET | `/api/requests` | List service requests |
| GET | `/api/requests?status=Submitted&priority=High&department=MotorVehicles` | Filter service requests |
| GET | `/api/requests/{id}` | Get one service request |
| POST | `/api/requests` | Create a service request |
| PUT | `/api/requests/{id}` | Update a service request |
| PATCH | `/api/requests/{id}/status` | Staff workflow status update |
| DELETE | `/api/requests/{id}` | Delete a service request |
| GET | `/api/reports/summary` | Request volume and workflow summary metrics |

## Database Migrations

The backend uses SQLite locally through EF Core. To create or update the local database:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project src\Gov_Service_Request_Portal.Infrastructure\Gov_Service_Request_Portal.Infrastructure.csproj --startup-project src\Gov_Service_Request_Portal.Api\Gov_Service_Request_Portal.Api.csproj
```

Local database files such as `Gov_Service_Request_Portal.db` are ignored and should not be committed.

## Local Run Instructions

Backend:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project src\Gov_Service_Request_Portal.Infrastructure\Gov_Service_Request_Portal.Infrastructure.csproj --startup-project src\Gov_Service_Request_Portal.Api\Gov_Service_Request_Portal.Api.csproj
dotnet run --project src\Gov_Service_Request_Portal.Api\Gov_Service_Request_Portal.Api.csproj
```

Frontend:

```powershell
cd GovServicePortal.Client
npm install
npm run dev
```

The frontend reads the backend URL from `VITE_API_BASE_URL`. Create a local `.env` only when you need to override the default; use `.env.example` as the placeholder template. Real `.env` files are ignored and should not be committed.

```text
VITE_API_BASE_URL=http://localhost:5157
```

The app runs locally and uses mock/demo data only.

## Seed Data

The initial migration seeds deterministic demo data:

- 5 fictional citizens
- 5 request categories
- 15 service requests
- 7 agency notes

All seeded names, emails, phone numbers, addresses, request descriptions, and notes are mock/demo values for portfolio use.

## Reporting

`GET /api/reports/summary` returns:

- `totalRequests`
- `openRequests`
- `resolvedRequests`
- `averageDaysOpen`
- `requestsByCategory`
- `requestsByStatus`

## Screenshots

Add screenshots here after running the frontend locally:

- Staff dashboard
- Citizen request submission
- Request list and filters
- Request detail view

## Future Improvements

- Add ASP.NET Core Identity for production-style authentication and authorization.
- Add deployment documentation for free/local-first hosting options.
