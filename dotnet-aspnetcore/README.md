# Hogwarts API – ASP.NET Core

.NET 10 · ASP.NET Core Minimal APIs · Dapper + Npgsql (plain SQL, no ORM).
Implements the API contract described in the repo-root README.

## Run

```bash
docker compose up -d          # from the repo root (database)
cd dotnet-aspnetcore
dotnet run                    # http://localhost:8080 (see Properties/launchSettings.json)
```

OpenAPI document (Development only): http://localhost:8080/openapi/v1.json

## Configuration

Reads `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`.
ASP.NET Core doesn't read `.env` files itself, so `Common/DotEnv.cs` loads them into environment
variables at startup. Priority, highest first:
real environment variables → `../.env` (repo root) → `./.env` → defaults.
Run from the project folder (`dotnet run` does this by default) so the relative paths resolve.

## Layout

```
Program.cs              # composition root: DI, middleware, endpoint mapping
Common/                 # DotEnv, DatabaseExtensions, ValidationFilter, ApiExceptionHandler, Problems
Houses/ Teachers/ Students/ Courses/
                        # per resource: model, request DTO, repository (SQL), endpoints
```
