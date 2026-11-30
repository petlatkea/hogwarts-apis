<?php

declare(strict_types=1);

namespace App\Providers;

use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    // Repositories only depend on the database connection, so the container
    // autowires them; nothing needs registering here yet.
    public function register(): void
    {
    }

    public function boot(): void
    {
    }
}
