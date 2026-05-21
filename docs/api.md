# API Documentation

The API uses JSON request and response bodies. In development, Swagger/OpenAPI is available at `/swagger`.

## Health

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/health` | Confirms the API is running |

Example response:

```json
{
  "status": "Healthy"
}
```

## List Requests

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/requests` | Returns all service requests |

Optional query parameters:

- `status`: `Submitted`, `InReview`, `Resolved`, or `Rejected`
- `category`: category name such as `PublicWorks`
- `priority`: `Low`, `Medium`, `High`, or `Urgent`
- `department`: assigned department such as `MotorVehicles`

Example:

```http
GET /api/requests?status=Submitted&priority=High&department=Permits
```

Example response:

```json
[
  {
    "id": 1,
    "citizenId": 1,
    "citizenName": "Alex Morgan",
    "title": "Permit application help",
    "description": "Demo request description.",
    "requestCategoryId": 3,
    "category": "Permits",
    "status": "Submitted",
    "priority": "High",
    "createdAt": "2026-01-15T09:00:00Z",
    "updatedAt": "2026-01-15T09:00:00Z",
    "assignedDepartment": "Permits",
    "resolutionNotes": null,
    "agencyNotes": []
  }
]
```

## Get Request By Id

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/requests/{id}` | Returns one service request |

Returns `404 Not Found` when the request does not exist.

## Create Request

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/api/requests` | Creates a new request |

Example request:

```json
{
  "citizenFirstName": "Morgan",
  "citizenLastName": "Lee",
  "citizenEmail": "morgan.lee@example.com",
  "citizenPhoneNumber": "555-0140",
  "citizenMailingAddress": "140 Demo Plaza",
  "title": "Streetlight outage",
  "description": "The streetlight near the community center is not working.",
  "requestCategoryId": 1,
  "priority": "Medium",
  "assignedDepartment": "PublicWorks"
}
```

Behavior:

- New requests always start as `Submitted`.
- `title`, `description`, `requestCategoryId`, and valid `priority` are required.
- Either provide an existing `citizenId` or provide citizen first name, last name, and email.
- The referenced category must exist.

Success returns `201 Created` with the created request body.

## Update Request

| Method | Endpoint | Purpose |
| --- | --- | --- |
| PUT | `/api/requests/{id}` | Updates request details |

Example request:

```json
{
  "title": "Updated streetlight outage",
  "description": "The outage is now affecting two lights near the community center.",
  "priority": "High",
  "assignedDepartment": "PublicWorks"
}
```

Returns `400 Bad Request` for invalid data and `404 Not Found` when the request does not exist.

## Update Request Status

| Method | Endpoint | Purpose |
| --- | --- | --- |
| PATCH | `/api/requests/{id}/status` | Updates workflow status |

Staff-only requests must include:

```http
X-User-Role: Staff
```

Example request:

```json
{
  "status": "Resolved",
  "resolutionNotes": "Demo request was reviewed and resolved."
}
```

Workflow rules:

- `Submitted` can move to `InReview` or `Rejected`.
- `InReview` can move to `Resolved` or `Rejected`.
- `Resolved` and `Rejected` are terminal.
- `Resolved` requires `resolutionNotes`.
- Missing staff role returns `403 Forbidden` for staff-only transitions.

## Delete Request

| Method | Endpoint | Purpose |
| --- | --- | --- |
| DELETE | `/api/requests/{id}` | Deletes a service request |

Returns `204 No Content` when deleted and `404 Not Found` when the request does not exist.

## Summary Report

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | `/api/reports/summary` | Returns request metrics |

Example response:

```json
{
  "totalRequests": 15,
  "openRequests": 9,
  "resolvedRequests": 4,
  "averageDaysOpen": 3.2,
  "requestsByCategory": [
    { "name": "PublicWorks", "count": 3 }
  ],
  "requestsByStatus": [
    { "name": "Submitted", "count": 5 }
  ]
}
```
