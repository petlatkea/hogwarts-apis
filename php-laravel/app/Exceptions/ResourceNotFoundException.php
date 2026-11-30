<?php

declare(strict_types=1);

namespace App\Exceptions;

use RuntimeException;

final class ResourceNotFoundException extends RuntimeException
{
    public static function for(string $resource, int $id): self
    {
        return new self("{$resource} with id {$id} not found");
    }
}
