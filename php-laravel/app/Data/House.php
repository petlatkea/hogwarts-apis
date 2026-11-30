<?php

declare(strict_types=1);

namespace App\Data;

use JsonSerializable;

final readonly class House implements JsonSerializable
{
    public function __construct(
        public int $id,
        public string $name,
        public string $founder,
        public string $color1,
        public string $color2,
    ) {
    }

    /** Expects the columns produced by HouseRepository::COLUMNS. */
    public static function fromRow(object $row): self
    {
        return new self(
            (int) $row->house_id,
            $row->house_name,
            $row->founder,
            $row->color1,
            $row->color2,
        );
    }

    public function jsonSerialize(): array
    {
        return get_object_vars($this);
    }
}
