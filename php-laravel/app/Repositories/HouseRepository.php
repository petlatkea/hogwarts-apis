<?php

declare(strict_types=1);

namespace App\Repositories;

use App\Data\House;
use Illuminate\Database\ConnectionInterface;

final class HouseRepository
{
    /** Column list with aliases, reusable by queries that join the house table (alias "h"). */
    public const COLUMNS = 'h.id AS house_id, h.name AS house_name, h.founder, h.color1, h.color2';

    public function __construct(private readonly ConnectionInterface $db)
    {
    }

    /** @return list<House> */
    public function findAll(): array
    {
        $rows = $this->db->select('SELECT '.self::COLUMNS.' FROM house h ORDER BY h.id');

        return array_map(House::fromRow(...), $rows);
    }

    public function find(int $id): ?House
    {
        $row = $this->db->selectOne(
            'SELECT '.self::COLUMNS.' FROM house h WHERE h.id = :id',
            ['id' => $id],
        );

        return $row ? House::fromRow($row) : null;
    }
}
