<?php

declare(strict_types=1);

namespace App\Repositories;

use App\Data\Teacher;
use Illuminate\Database\ConnectionInterface;
use LogicException;

final class TeacherRepository
{
    private const SELECT = 'SELECT t.id, t.name, '.HouseRepository::COLUMNS.'
        FROM teacher t
        JOIN house h ON h.id = t.house_id';

    public function __construct(private readonly ConnectionInterface $db)
    {
    }

    /** @return list<Teacher> */
    public function findAll(): array
    {
        return array_map(Teacher::fromRow(...), $this->db->select(self::SELECT.' ORDER BY t.id'));
    }

    public function find(int $id): ?Teacher
    {
        $row = $this->db->selectOne(self::SELECT.' WHERE t.id = :id', ['id' => $id]);

        return $row ? Teacher::fromRow($row) : null;
    }

    /** @param array{name: string, houseId: int|string} $data */
    public function create(array $data): Teacher
    {
        $row = $this->db->selectOne(
            'INSERT INTO teacher (name, house_id)
             VALUES (:name, :house_id)
             RETURNING id',
            ['name' => $data['name'], 'house_id' => (int) $data['houseId']],
        );

        return $this->find((int) $row->id) ?? throw new LogicException('Inserted teacher not found.');
    }

    /** @param array{name: string, houseId: int|string} $data */
    public function update(int $id, array $data): ?Teacher
    {
        $affected = $this->db->update(
            'UPDATE teacher
             SET name = :name, house_id = :house_id
             WHERE id = :id',
            ['id' => $id, 'name' => $data['name'], 'house_id' => (int) $data['houseId']],
        );

        return $affected === 0 ? null : $this->find($id);
    }

    public function delete(int $id): bool
    {
        return $this->db->delete('DELETE FROM teacher WHERE id = :id', ['id' => $id]) > 0;
    }
}
