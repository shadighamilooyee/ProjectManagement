# Project Management API

A simple team task management REST API built with **ASP.NET Core Minimal APIs**, **Clean Architecture** and **CQRS**.

## Features

- JWT-based authentication (register / login)
- User management
- Teams and team members
- Projects
- Tasks with assignee and status (`Todo`, `InProgress`, `InReview`, `Done`)
- Centralized error handling (ProblemDetails)
- Swagger UI documentation

## Tech Stack

- **.NET 10** / C#
- **ASP.NET Core Minimal APIs**
- **Entity Framework Core 10** with **SQL Server** (code-first migrations)
- **JWT Bearer Authentication**
- **Swashbuckle (Swagger / OpenAPI)**
- Custom lightweight **CQRS** messaging (`ICommand`, `IQuery`, `IRequestHandler`, `ISender`)

## Project Structure

```
src/
├── Api/WebApplication        # Minimal API endpoints, DI, Swagger, auth setup
├── Core/
│   ├── Domain                # Entities, enums, DTOs
│   └── Application           # Commands, queries, handlers, interfaces, exceptions
└── Infrastructure/Persistence # EF Core DbContext, configurations, migrations, JWT/Password services
```

## API Endpoints

| Area     | Routes |
|----------|--------|
| Auth     | `POST /api/auth/register`, `POST /api/auth/login` |
| Users    | `GET /api/users`, `GET /api/users/{id}` |
| Teams    | `GET /api/teams`, `GET /api/teams/{id}`, `POST /api/teams`, `POST /api/teams/{teamId}/members` |
| Projects | `GET /api/projects`, `GET /api/projects/{id}`, `POST /api/projects` |
| Tasks    | `GET /api/tasks`, `GET /api/tasks/{id}`, `POST /api/tasks`, `PUT /api/tasks/{id}`, `PATCH /api/tasks/{id}/status`, `PUT /api/tasks/{id}/assignee`, `DELETE /api/tasks/{id}` |

All routes except `/api/auth/*` require a Bearer token.

## Getting Started

1. **Configure** `src/Api/WebApplication/appsettings.json`:
   - `ConnectionStrings:DefaultConnection` — your SQL Server connection string
   - `Jwt:Issuer`, `Jwt:Audience`, `Jwt:Key` (at least 32 bytes), `Jwt:ExpiryMinutes`

2. **Apply migrations**:
   ```bash
   dotnet ef database update --project src/Infrastructure/Persistence --startup-project src/Api/WebApplication
   ```

3. **Run the API**:
   ```bash
   dotnet run --project src/Api/WebApplication
   ```

4. Open Swagger (Development): `http://localhost:5218/swagger`

## Credit

This project was built with the help of the model **DeepSeek V4.1 Flash 1214 Free** (via OpenCode).
