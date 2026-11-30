<?php

declare(strict_types=1);

namespace App\Repositories;

use App\Data\Student;
use Illuminate\Database\ConnectionInterface;
use LogicException;

final class StudentRepository
{
    private const SELECT = 'SELECT s.id, s.name, s.school_year, '.HouseRepository::COLUMNS.'
        FROM student s
        JOIN house h ON h.id = s.house_id';

    public function __construct(private readonly ConnectionInterface $db)
    {
    }

    /** @return list<Student> */
    public function findAll(): array
    {
        return array_map(Student::fromRow(...), $this->db->select(self::SELECT.' ORDER BY s.id'));
    }

    public function find(int $id): ?Student
    {
        $row = $this->db->selectOne(self::SELECT.' WHERE s.id = :id', ['id' => $id]);

        return $row ? Student::fromRow($row) : null;
    }

    public function exists(int $id): bool
    {
        return $this->db->selectOne('SELECT 1 AS found FROM student WHERE id = :id', ['id' => $id]) !== null;
    }

    /** @param array{name: string, houseId: int|string, schoolYear: int|string} $data */
    public function create(array $data): Student
    {
        $row = $this->db->selectOne(
            'INSERT INTO student (name, house_id, school_year)
             VALUES (:name, :house_id, :school_year)
             RETURNING id',
            [
                'name' => $data['name'],
                'house_id' => (int) $data['houseId'],
                'school_year' => (int) $data['schoolYear'],
            ],
        );

        return $this->find((int) $row->id) ?? throw new LogicException('Inserted student not found.');
    }

    /** @param array{name: string, houseId: int|string, schoolYear: int|string} $data */
    public function update(int $id, array $data): ?Student
    {
        $affected = $this->db->update(
            'UPDATE student
             SET name = :name, house_id = :house_id, school_year = :school_year
             WHERE id = :id',
            [
                'id' => $id,
                'name' => $data['name'],
                'house_id' => (int) $data['houseId'],
                'school_year' => (int) $data['schoolYear'],
            ],
        );

        return $affected === 0 ? null : $this->find($id);
    }

    public function delete(int $id): bool
    {
        return $this->db->delete('DELETE FROM student WHERE id = :id', ['id' => $id]) > 0;
    }
}
