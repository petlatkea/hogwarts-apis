# Hogwarts API – Laravel

PHP 8.2+ · Laravel 12 · plain SQL through the database connection (no Eloquent) · Form Requests for validation.
Implements the API contract described in the repo-root README.

## Run

Requires PHP 8.2+ with the `pdo_pgsql` extension (`php -m | grep pdo_pgsql`) and Composer.

```bash
docker compose up -d                 # from the repo root (database)
cd php-laravel
composer install
php artisan serve --port=8080        # http://localhost:8080
```

## Configuration

Reads `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` from the **repo-root `.env`**
(`bootstrap/app.php` points Laravel's environment path one level up). Real environment variables
take precedence over the file. `config/database.php` maps these names onto the pgsql connection.
No `APP_KEY` is needed: the API is stateless and encrypts nothing.
Add `APP_DEBUG=true` to the root `.env` while developing if you want error messages in 500 responses.

## Layout

```
app/
├── Data/                  # readonly response DTOs (JsonSerializable, camelCase on the wire)
├── Exceptions/            # ResourceNotFoundException
├── Http/
│   ├── Controllers/       # thin: validate → repository → JSON
│   ├── Requests/          # Form Request validation rules
│   └── Problem.php        # RFC 9457 problem+json builder
├── Providers/
└── Repositories/          # all SQL lives here
bootstrap/app.php          # routing, exception → problem+json mapping, shared .env path
config/                    # app.php, database.php (everything else uses framework defaults)
routes/api.php             # served under /api
```
