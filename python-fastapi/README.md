# Hogwarts API – FastAPI

Python 3.11+ · FastAPI · psycopg 3 (async, connection pool) · plain SQL · Pydantic v2.
Implements the API contract described in the repo-root README.

## Run

```bash
docker compose up -d                # from the repo root (database)
cd python-fastapi
python -m venv .venv && source .venv/bin/activate     # Windows: .venv\Scripts\activate
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8080
```

Interactive docs: http://localhost:8080/docs

## Configuration

Reads `DB_URL`, `DB_USER`, `DB_PASSWORD`. Priority, highest first:
real environment variables → `<repo root>/.env` → `python-fastapi/.env` → defaults.
A JDBC-style `DB_URL` (`jdbc:postgresql://...`) is accepted; the `jdbc:` prefix is stripped.
Other keys in the shared `.env` are ignored.

## Layout

```
app/
├── main.py            # app creation, lifespan (pool open/close), router registration
├── config.py          # pydantic-settings, .env loading
├── database.py        # connection pool factory
├── dependencies.py    # get_connection / Conn dependency
├── exceptions.py      # NotFoundError + handlers → problem+json (404, 409, 400)
├── schemas/           # Pydantic request/response models (camelCase on the wire)
├── repositories/      # SQL lives here
└── routers/           # HTTP layer, one router per resource
```

Windows note: psycopg's async mode needs the selector event loop; if you hit
"Psycopg cannot use the ProactorEventLoop", run under WSL/Docker or set
`asyncio.set_event_loop_policy(asyncio.WindowsSelectorEventLoopPolicy())`.
