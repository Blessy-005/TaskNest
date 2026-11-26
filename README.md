# TaskNest – Angular + ASP.NET Core Web API

A beginner-friendly full-stack task management application with:
- Angular standalone frontend
- ASP.NET Core 10 Web API
- Entity Framework Core + SQL Server Express
- Task CRUD, dashboard statistics, search and filtering

## Prerequisites
- .NET 10 SDK
- Node.js compatible with Angular 20 (Node.js 20.19+ recommended)
- npm
- Angular CLI 20
- SQL Server Express (`.\SQLEXPRESS`)
- Optional: SQL Server Management Studio and Postman

> Package versions are pinned to the Angular 20 / .NET 10 generation. If your installed Angular CLI is a different major version, tell your mentor before upgrading or changing packages.

## Folder structure
- `backend/TaskNest.API` – Web API, EF Core, services, DTOs and controller
- `frontend/tasknest-ui` – Angular application
- `docs/LEARNING_ROADMAP.md` – guided implementation and revision plan
- `docs/API_REFERENCE.md` – endpoint reference

## 1. Configure the database
Open `backend/TaskNest.API/appsettings.json`. The default connection string uses:

`Server=.\\SQLEXPRESS;Database=TaskNestDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

Change it if your SQL Server instance differs.

## 2. Run the backend
Open PowerShell in `backend/TaskNest.API`:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

If `dotnet-ef` is already installed, update it to a compatible 10.x version instead of installing another copy.

The API will print its local HTTP/HTTPS addresses. Swagger is enabled in Development.

## 3. Run the Angular frontend
Open another PowerShell window in `frontend/tasknest-ui`:

```powershell
npm install
npm start
```

Open `http://localhost:4200`.

The API base URL is configured in `src/environments/environment.ts`. Update it to match the backend URL printed by `dotnet run` (default: `https://localhost:7001`).

If your browser reports a local HTTPS certificate issue, trust the ASP.NET Core development certificate:

```powershell
dotnet dev-certs https --trust
```

You can also use the backend HTTP URL in `environment.ts` during local development.

## 4. Test the API
See `docs/API_REFERENCE.md`. Test GET, POST, PUT, DELETE and dashboard endpoints in Postman before relying on the Angular UI.

## Learning note
This project is provided as a working reference implementation. To learn it properly, do not just run it. Follow `docs/LEARNING_ROADMAP.md`, inspect each file, trace one request from Angular component → Angular service → API controller → service → EF Core → SQL Server, and then try implementing the next feature yourself.

## Current scope
- No authentication or authorization in Version 1.
- No pagination or file uploads.
- Task priority: Low, Medium, High.
- Task status: Pending, InProgress, Completed.
