# TaskNest Learning Roadmap

Work through the project in small checkpoints. Do not try to understand every file at once.

## Checkpoint 1 – Understand the architecture
1. Start the API and frontend.
2. Identify the Angular app entry point, routes, components and service.
3. Identify `Program.cs`, `TaskItem`, `AppDbContext`, DTOs, service and controller.
4. Draw the request lifecycle for `GET /api/tasks`.

## Checkpoint 2 – Backend setup
Study:
- `Program.cs`: service registration, middleware pipeline, CORS and Swagger.
- `appsettings.json`: connection string.
- `TaskItem.cs`: entity and data annotations.
- `AppDbContext.cs`: DbContext and DbSet.
- EF Core migrations and database update.

Exercises:
- Add a `Category` property to the entity and DTOs.
- Create a migration and update the database.
- Explain why a migration is needed.

## Checkpoint 3 – DTOs and validation
Study:
- `CreateTaskDto`, `UpdateTaskDto`, `TaskResponseDto`.
- Required fields and string length validation.
- Why the API does not expose the EF entity directly.

Exercises:
- Add a maximum title length.
- Try submitting an empty title in Postman.
- Explain the validation response.

## Checkpoint 4 – Service layer and CRUD
Study:
- `ITaskService` and `TaskService`.
- Constructor injection.
- `async` / `await`.
- LINQ: `Where`, `OrderByDescending`, `Select`, `CountAsync`, `ToListAsync`.
- Controller action methods and HTTP status codes.

Exercises:
- Trace POST from controller to SQL Server.
- Change the ordering of tasks.
- Explain the difference between `FirstOrDefaultAsync` and `ToListAsync`.

## Checkpoint 5 – Postman
Test each endpoint in `API_REFERENCE.md`.
Try:
- A valid create request.
- An invalid create request.
- A task ID that does not exist.
- Updating a task.
- Deleting a task twice.

## Checkpoint 6 – Angular fundamentals
Study:
- Standalone components and component metadata.
- Template interpolation and event binding.
- TypeScript interfaces.
- Reactive Forms and validators.
- Angular Router and `router-outlet`.

Exercises:
- Find where the task form gets its initial values.
- Explain how the edit form knows which task to load.
- Add a small validation message.

## Checkpoint 7 – Angular services and HTTP
Study:
- `provideHttpClient()` in `app.config.ts`.
- `TaskService` and `HttpClient`.
- Observables and `subscribe`.
- Environment configuration.
- API base URL and CORS.

Exercises:
- Trace `loadTasks()` from component to API.
- Inspect the Network tab in browser developer tools.
- Temporarily change the API URL and observe the error.

## Checkpoint 8 – End-to-end CRUD
Create, view, edit and delete tasks in the browser.
For each action, identify:
1. HTML event or form submission.
2. Component method.
3. Angular service method.
4. HTTP method and URL.
5. Controller action.
6. Backend service method.
7. EF Core operation.
8. HTTP response.
9. UI refresh.

## Checkpoint 9 – Dashboard and filtering
Study the dashboard DTO and aggregation queries.
Try combining search, status and priority filters.

## Checkpoint 10 – Git and interview revision
Suggested commits:
- `chore: initialize TaskNest project`
- `feat: configure backend and database`
- `feat: implement task CRUD endpoints`
- `feat: add dashboard statistics`
- `feat: initialize Angular frontend`
- `feat: integrate Angular with task API`
- `feat: implement task management UI`
- `feat: add task search and filtering`
- `docs: add project learning guide`

Interview questions:
1. What is the difference between a component and a service?
2. Why use an interface in TypeScript?
3. What is an Observable?
4. What is dependency injection?
5. What is the difference between an entity and a DTO?
6. What is DbContext?
7. What is the difference between `IEnumerable` and `IQueryable`?
8. What does `async` / `await` do?
9. What is CORS?
10. What happens between an Angular click and a SQL INSERT?

## Suggested teaching rule
Learn one file or one small concept at a time. After reading a file, explain its responsibility in your own words before moving on.
