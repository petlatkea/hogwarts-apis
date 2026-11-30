# Hogwarts API – Java Spring Boot

Java 21 · Spring Boot 3 · Maven · JdbcClient (plain SQL).
Implements the API contract described in the repo-root README.

## Run

```bash
docker compose up -d                 # from the repo root
cd spring-boot
mvn spring-boot:run                  # http://localhost:8080
```

## Configuration

Reads `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` from .env file in local-folder if present, else from root-folder. Constructs DB_URL from host, port and name.

## Layout


