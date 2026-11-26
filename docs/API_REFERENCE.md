# TaskNest API Reference

Base URL: use the URL printed by `dotnet run`, for example `https://localhost:7001`.

## Get all tasks
`GET /api/tasks`

Optional query parameters:
- `search`: matches title or description
- `status`: Pending, InProgress or Completed
- `priority`: Low, Medium or High

Example:
`GET /api/tasks?search=angular&status=Pending&priority=High`

## Get one task
`GET /api/tasks/{id}`

Returns 404 if the task does not exist.

## Create task
`POST /api/tasks`

```json
{
  "title": "Revise Angular services",
  "description": "Understand HttpClient and Observables",
  "priority": "High",
  "status": "Pending",
  "dueDate": "2026-12-01T00:00:00"
}
```

Returns 201 Created and the created task.

## Update task
`PUT /api/tasks/{id}`

```json
{
  "title": "Revise Angular services",
  "description": "Practise HttpClient and Observables",
  "priority": "Medium",
  "status": "InProgress",
  "dueDate": "2026-12-02T00:00:00"
}
```

Returns 204 No Content on success, 404 if not found.

## Delete task
`DELETE /api/tasks/{id}`

Returns 204 No Content on success, 404 if not found.

## Dashboard
`GET /api/tasks/dashboard`

Returns total, pending, in-progress and completed counts.
