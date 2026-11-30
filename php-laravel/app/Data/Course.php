<?php

declare(strict_types=1);

namespace App\Data;

use JsonSerializable;

final readonly class Course implements JsonSerializable
{
    /** @param list<Student> $students */
    public function __construct(
        public int $id,
        public string $name,
        public int $schoolYear,
        public Teacher $teacher,
        public array $students = [],
    ) {
    }

    /** Expects the columns produced by CourseRepository::SELECT. */
    public static function fromRow(object $row): self
    {
        return new self(
            (int) $row->id,
            $row->name,
            (int) $row->school_year,
            new Teacher((int) $row->teacher_id, $row->teacher_name, House::fromRow($row)),
        );
    }

    /** @param list<Student> $students */
    public function withStudents(array $students): self
    {
        return new self($this->id, $this->name, $this->schoolYear, $this->teacher, $students);
    }

    public function jsonSerialize(): array
    {
        return get_object_vars($this);
    }
}
