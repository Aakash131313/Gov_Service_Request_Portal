# Gov_Service_Request_Portal

Gov_Service_Request_Portal is a portfolio-focused full stack government service request portal. Citizens submit service requests, and agency staff can review, update, and resolve them through a clean enterprise-style workflow.

## Phase Status

Phase 2 adds validation, service-layer business rules, request filtering, and lightweight staff-only workflow checks through the `X-User-Role: Staff` header.

## Public Repository Safety

This project is designed to be safe for public portfolio use.

- No secrets are required to build or run the project locally.
- No API keys, tokens, passwords, private certificates, or paid services are used.
- SQLite is used for local development through EF Core.
- All future seed data must be fictional mock/demo data only.
- Environment variables should be used for any future secret configuration.

## Approved Local Stack

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQLite
- Swagger/OpenAPI
- xUnit

## Current API Endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/health` | Basic service health check |
| GET | `/api/requests` | List service requests |
| GET | `/api/requests/{id}` | Get one service request |
| POST | `/api/requests` | Create a service request |
| PUT | `/api/requests/{id}` | Update a service request |
| PATCH | `/api/requests/{id}/status` | Staff workflow status update |
| DELETE | `/api/requests/{id}` | Delete a service request |

## Future Improvements

- Add ASP.NET Core Identity for production-style authentication and authorization.
- Add database migrations and fictional seed data.
- Add the React TypeScript dashboard.
- Expand backend test coverage for business rules and reporting.
