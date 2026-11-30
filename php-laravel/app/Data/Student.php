<?php

declare(strict_types=1);

namespace App\Data;

use JsonSerializable;

final readonly class Student implements JsonSerializable
{
    public function __construct(
        public int $id,
        public string $name,
        public House $house,
        public int $schoolYear,
    ) {
    }

    public static function fromRow(object $row): self
    {
        return new self(
            (int) $row->id,
            $row->name,
            House::fromRow($row),
            (int) $row->school_year,
        );
    }

    public function jsonSerialize(): array
    {
        return get_object_vars($this);
    }
}
