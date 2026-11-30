<?php

use App\Exceptions\ResourceNotFoundException;
use App\Http\Problem;
use Illuminate\Database\QueryException;
use Illuminate\Foundation\Application;
use Illuminate\Foundation\Configuration\Exceptions;
use Illuminate\Http\Request;
use Illuminate\Validation\ValidationException;
use Symfony\Component\HttpKernel\Exception\HttpExceptionInterface;

const PG_FOREIGN_KEY_VIOLATION = '23503';

$app = Application::configure(basePath: dirname(__DIR__))
    ->withRouting(
        api: __DIR__.'/../routes/api.php', // routes are prefixed with /api automatically
    )
    ->withExceptions(function (Exceptions $exceptions): void {
        // This is a JSON API: never render HTML error pages.
        $exceptions->shouldRenderJsonWhen(fn () => true);

        // Expected conditions are not worth a log entry.
        $exceptions->dontReport(ResourceNotFoundException::class);
        $exceptions->report(function (QueryException $e) {
            if ($e->getCode() === PG_FOREIGN_KEY_VIOLATION) {
                return false;
            }
        });

        // Render everything as RFC 9457 problem+json, matching the other backends.
        $exceptions->render(fn (ResourceNotFoundException $e, Request $request) =>
            Problem::response(404, $e->getMessage(), $request));

        // Laravel defaults to 422; the shared API contract says 400.
        $exceptions->render(fn (ValidationException $e, Request $request) =>
            Problem::response(400, implode('; ', collect($e->errors())->flatten()->all()), $request));

        $exceptions->render(function (QueryException $e, Request $request) {
            if ($e->getCode() === PG_FOREIGN_KEY_VIOLATION) {
                return Problem::response(
                    409,
                    'The operation violates a database constraint (a referenced entity does not exist, '
                    .'or the entity is still in use).',
                    $request,
                );
            }

            return null; // anything else falls through to the 500 handler below
        });

        // Unknown routes (404), wrong method (405), malformed JSON (400), ...
        $exceptions->render(fn (HttpExceptionInterface $e, Request $request) =>
            Problem::response($e->getStatusCode(), $e->getMessage() ?: null, $request));

        $exceptions->render(fn (Throwable $e, Request $request) =>
            Problem::response(500, config('app.debug') ? $e->getMessage() : null, $request));
    })
    ->create();

// The shared .env lives in the repository root, one level above this project.
$app->useEnvironmentPath(dirname(__DIR__, 2));

return $app;
