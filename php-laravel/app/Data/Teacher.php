<?php

declare(strict_types=1);

namespace App\Data;

use JsonSerializable;

final readonly class Teacher implements JsonSerializable
{
    public function __construct(
        public int $id,
        public string $name,
        public House $house,
    ) {
    }

    public static function fromRow(object $row): self
    {
        return new self((int) $row->id, $row->name, House::fromRow($row));
    }

    public function jsonSerialize(): array
    {
        return get_object_vars($this);
    }
}
