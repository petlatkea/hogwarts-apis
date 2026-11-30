<?php

// Connection settings use the variable names shared by all Hogwarts backends:
// DB_HOST, DB_PORT, DB_NAME, DB_USER, DB_PASSWORD.

return [

    'default' => 'pgsql',

    'connections' => [

        'pgsql' => [
            'driver' => 'pgsql',
            'host' => env('DB_HOST', 'localhost'),
            'port' => env('DB_PORT', '5432'),
            'database' => env('DB_NAME', 'hogwarts'),
            'username' => env('DB_USER', 'hogwarts'),
            'password' => env('DB_PASSWORD', 'hogwarts'),
            'charset' => 'utf8',
            'prefix' => '',
            'prefix_indexes' => true,
            'search_path' => 'public',
            'sslmode' => 'prefer',
        ],

    ],

    'migrations' => [
        'table' => 'migrations',
        'update_date_on_publish' => true,
    ],

];
