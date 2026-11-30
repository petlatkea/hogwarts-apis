# Hogwarts API – multi-implementation project

Several backends, one PostgreSQL database, one API contract.

```
hogwarts-api/
├── api-bruno/                # Bruno Collection for testing the API of any implementation
├── docker-compose.yml        # PostgreSQL 17, auto-loads database/init/*.sql
├── database/init/
│   ├── 01-schema.sql         # tables, constraints, indexes
│   └── 02-seed.sql           # sample data
├── dotnet-aspnetcore/        # .NET 10 · ASP.NET Core Minimal APIs · Dapper + Npgsql (plain SQL, no ORM).
├── nestjs-typescript/        # Node 20+ · NestJS 11 · TypeScript · node-postgres (`pg`, plain SQL) · class-validator.
├── php-laravel/              # PHP 8.2+ · Laravel 12 · plain SQL (no Eloquent) · Form Requests for validation.
├── python-fastapi/           # Python 3.11+ · FastAPI · psycopg 3 (async, connection pool) · plain SQL · Pydantic v2.
├── ruby-rails/               # Ruby 3.2+ · Rails 8 (API mode) · PostgreSQL via ActiveRecord's connection with hand-written SQL (no models, no migrations).
└── spring-boot/              # Java 21 · Spring Boot 3 · Maven · JdbcClient (plain SQL)
```

## Run
```bash
docker compose up -d                 # from the repo root
```
to start database - alternatively use an existing database connection.

Run .sql scripts in database/init folder to initialize database - only needed once for all variations of api.

Go to each folder to checkout how to run that version - note that you'll need to have the deployment-environment installed locally!

To reset the database: `docker compose down -v && docker compose up -d`.

## API contract (shared by all implementations)

| Method | Path | Notes |
|---|---|---|
| GET | `/api/houses`, `/api/houses/{id}` | read-only |
| GET / POST | `/api/teachers` | POST → 201 + `Location` |
| GET / PUT / DELETE | `/api/teachers/{id}` | |
| GET / POST | `/api/students` | |
| GET / PUT / DELETE | `/api/students/{id}` | |
| GET / POST | `/api/courses` | |
| GET / PUT / DELETE | `/api/courses/{id}` | |
| PUT | `/api/courses/{courseId}/students/{studentId}` | enroll (idempotent) → 204 |
| DELETE | `/api/courses/{courseId}/students/{studentId}` | un-enroll → 204 / 404 |

**Request bodies**

```jsonc
// Teacher
{ "name": "Pomona Sprout", "houseId": 4 }
// Student (schoolYear 1–7)
{ "name": "Neville Longbottom", "houseId": 1, "schoolYear": 5 }
// Course (students are managed through the enrollment endpoints)
{ "name": "Defence Against the Dark Arts", "schoolYear": 5, "teacherId": 1 }
```

**Response shapes**

```jsonc
// House
{ "id": 1, "name": "Gryffindor", "founder": "Godric Gryffindor", "color1": "scarlet", "color2": "gold" }
// Teacher
{ "id": 1, "name": "Minerva McGonagall", "house": { /* House */ } }
// Student
{ "id": 1, "name": "Harry Potter", "house": { /* House */ }, "schoolYear": 5 }
// Course
{ "id": 1, "name": "Transfiguration", "schoolYear": 5,
  "teacher":  { /* Teacher */ },
  "students": [ /* Student, ... */ ] }
```

**Status codes:** 200 OK · 201 Created · 204 No Content · 400 validation error ·
404 not found · 409 constraint violation (unknown `houseId`/`teacherId`, or deleting a teacher who still has courses).
Errors use RFC 9457 `application/problem+json`.

## Quick smoke test

```bash
curl localhost:8080/api/courses/1
curl -X POST localhost:8080/api/students -H 'Content-Type: application/json' \
     -d '{"name":"Neville Longbottom","houseId":1,"schoolYear":5}'
curl -X PUT localhost:8080/api/courses/1/students/7
```
