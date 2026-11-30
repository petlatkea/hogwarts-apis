# Hogwarts API – Ruby on Rails

Ruby 3.2+ · Rails 8 (API mode) · PostgreSQL via ActiveRecord's connection with hand-written SQL (no models, no migrations).
Implements the API contract described in the repo-root README.

## Run

Requires Ruby 3.2+ and the PostgreSQL client headers for the `pg` gem (`libpq-dev` on Debian/Ubuntu).

```bash
docker compose up -d            # from the repo root (database)
cd ruby-rails
bundle install
bin/rails server -p 8080        # http://localhost:8080
```

## Configuration

Reads `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` through `config/database.yml`.
`config/application.rb` loads the `.env` files with the `dotenv` gem before Rails reads that file.
Priority, highest first: real environment variables → `../.env` (repo root) → `./.env` → defaults.
For production set `SECRET_KEY_BASE` (Rails requires it even though this API sets no cookies).

## Layout

```
app/
├── controllers/            # thin: validate → repository → JSON
│   └── concerns/error_handling.rb   # rescue_from → problem+json (404, 400, 409, 500)
├── errors/                 # ResourceNotFound
├── forms/                  # ActiveModel request validation (no ActiveRecord)
└── repositories/           # all SQL lives here
config/
├── application.rb          # railties, dotenv loading
├── database.yml
└── routes.rb               # served under /api, catch-all 404
lib/db.rb                   # small wrapper for named-bind SQL on ActiveRecord's connection
```
