# Architecture

Gov_Service_Request_Portal is structured as a small enterprise-style full stack application. The backend owns validation, workflow rules, persistence, and reporting. The frontend provides a clean dashboard for citizens and staff while calling the backend through a centralized API client.

## Frontend And Backend Flow

The React app runs locally through Vite and reads the API base URL from `VITE_API_BASE_URL`. Pages call `src/api/client.ts`, which wraps the ASP.NET Core REST endpoints and returns typed data to React components.

Typical flow:

1. A page component collects user input or filters.
2. The frontend API client sends an HTTP request to the ASP.NET Core API.
3. The controller accepts DTOs or query parameters.
4. The service layer validates business rules and coordinates data access.
5. EF Core queries SQLite and maps entities back to DTO responses.
6. The React page updates loading, error, empty, or success states.

## ASP.NET Core API Layer

`Gov_Service_Request_Portal.Api` contains the HTTP boundary:

- `HealthController` provides a basic readiness endpoint.
- `RequestsController` exposes CRUD and staff status workflow endpoints.
- `ReportsController` exposes summary reporting.
- `Program.cs` configures Swagger/OpenAPI, EF Core, CORS for local Vite development, dependency injection, and JSON enum serialization.

Controllers stay thin. They translate HTTP input into DTO calls, then convert service results into `200`, `201`, `204`, `400`, `403`, or `404` responses.

## Core Layer

`Gov_Service_Request_Portal.Core` contains domain-facing types:

- Entities: `Citizen`, `ServiceRequest`, `AgencyNote`, and `RequestCategory`.
- Enums: `RequestStatus` and `RequestPriority`.
- DTOs: request, update, status, report, category, citizen, and agency note shapes.
- Interfaces: service contracts for request and report operations.
- Shared result types for consistent business error handling.

DTOs keep EF entities from being exposed directly through the API.

## EF Core And SQLite Data Layer

`Gov_Service_Request_Portal.Infrastructure` contains the data implementation:

- `GovServiceDbContext` configures relationships, enum conversion, and seed data.
- EF Core migrations create the SQLite schema.
- `DatabaseSeedData` provides deterministic mock/demo citizens, categories, requests, and agency notes.
- `ServiceRequestService` performs CRUD, filtering, validation, and workflow rules.
- `ReportService` calculates summary metrics with EF Core LINQ queries.

SQLite is used locally because it is free, portable, and easy to run without server setup. The project still uses EF Core abstractions, so moving to SQL Server later would involve adding the SQL Server provider, changing the connection string/provider registration, and creating or applying provider-appropriate migrations.

## DTO And Service Layer Purpose

The service layer centralizes application behavior so controllers and tests do not duplicate business rules. It enforces:

- New requests start as `Submitted`.
- Citizen submissions can create a new citizen record from the entered contact information.
- `UpdatedAt` changes when a request changes.
- Staff-only transitions for `InReview`, `Resolved`, and `Rejected`.
- Resolution notes are required for `Resolved`.
- Invalid status transitions fail clearly.
- Filters are combinable across status, category, priority, and department.

DTOs define clear input and output contracts and apply basic validation attributes before service methods persist changes.

## Staff Role Header Approach

Phase 2 introduced a lightweight role model for demonstration purposes. Staff-only status updates require:

```http
X-User-Role: Staff
```

This keeps the project easy to run locally while still showing authorization-aware workflow logic. A production version should replace this with ASP.NET Core Identity, authenticated users, roles, policies, and audit logging.

## Reporting Endpoint Design

`GET /api/reports/summary` returns:

- total request count
- open request count
- resolved request count
- average days open
- requests grouped by category
- requests grouped by status

Open requests are all requests that are not `Resolved` and not `Rejected`. Average days open uses `UpdatedAt` for closed requests and current UTC time for open requests. Grouped counts are computed through EF Core LINQ so the database does the aggregation work.
