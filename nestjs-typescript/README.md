# Hogwarts API – NestJS

Node 20+ · NestJS 11 · TypeScript · node-postgres (`pg`, plain SQL) · class-validator.
Implements the API contract described in the repo-root README.

## Run

```bash
docker compose up -d            # from the repo root (database)
cd nestjs-typescript
npm install
npm run start:dev               # http://localhost:8080  (override with PORT)
```

Production build: `npm run build && npm run start:prod`.

## Configuration

Reads `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` (and optionally `PORT`) via `@nestjs/config`.
Priority, highest first: real environment variables → `../.env` (repo root) → `./.env` → defaults.
Paths are relative to the working directory, so run the npm scripts from this folder.

## Layout

```
src/
├── main.ts                      # global prefix /api, ValidationPipe
├── app.module.ts                # ConfigModule, feature modules, global exception filter
├── common/problem-details.filter.ts   # every error → problem+json (404, 400, 409, 500)
├── database/                    # global module wrapping the pg Pool
└── houses/ teachers/ students/ courses/
    ├── *.module.ts  *.controller.ts  *.service.ts
    ├── *.repository.ts          # all SQL lives here
    ├── *.model.ts               # response shapes
    └── dto/                     # request DTOs with class-validator rules
```
