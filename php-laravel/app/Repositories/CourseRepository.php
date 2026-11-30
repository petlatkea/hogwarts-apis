<?php

declare(strict_types=1);

namespace App\Repositories;

use App\Data\Course;
use App\Data\Student;
use Illuminate\Database\ConnectionInterface;
use LogicException;

final class CourseRepository
{
    private const SELECT = 'SELECT c.id, c.name, c.school_year,
               t.id AS teacher_id, t.name AS teacher_name,
               '.HouseRepository::COLUMNS.'
        FROM course c
        JOIN teacher t ON t.id = c.teacher_id
        JOIN house h   ON h.id = t.house_id';

    private const SELECT_ENROLLED_STUDENTS = 'SELECT cs.course_id, s.id, s.name, s.school_year, '.HouseRepository::COLUMNS.'
        FROM course_student cs
        JOIN student s ON s.id = cs.student_id
        JOIN house h   ON h.id = s.house_id';

    public function __construct(private readonly ConnectionInterface $db)
    {
    }

    /**
     * Two queries (courses, then all enrollments) instead of one per course.
     *
     * @return list<Course>
     */
    public function findAll(): array
    {
        $courseRows = $this->db->select(self::SELECT.' ORDER BY c.id');

        $studentsByCourse = [];
        foreach ($this->db->select(self::SELECT_ENROLLED_STUDENTS.' ORDER BY s.name') as $row) {
            $studentsByCourse[(int) $row->course_id][] = Student::fromRow($row);
        }

        return array_map(
            fn (object $row) => Course::fromRow($row)->withStudents($studentsByCourse[(int) $row->id] ?? []),
            $courseRows,
        );
    }

    public function find(int $id): ?Course
    {
        $row = $this->db->selectOne(self::SELECT.' WHERE c.id = :id', ['id' => $id]);
        if ($row === null) {
            return null;
        }

        $students = array_map(
            Student::fromRow(...),
            $this->db->select(
                self::SELECT_ENROLLED_STUDENTS.' WHERE cs.course_id = :id ORDER BY s.name',
                ['id' => $id],
            ),
        );

        return Course::fromRow($row)->withStudents($students);
    }

    public function exists(int $id): bool
    {
        return $this->db->selectOne('SELECT 1 AS found FROM course WHERE id = :id', ['id' => $id]) !== null;
    }

    /** @param array{name: string, schoolYear: int|string, teacherId: int|string} $data */
    public function create(array $data): Course
    {
        $row = $this->db->selectOne(
            'INSERT INTO course (name, school_year, teacher_id)
             VALUES (:name, :school_year, :teacher_id)
             RETURNING id',
            [
                'name' => $data['name'],
                'school_year' => (int) $data['schoolYear'],
                'teacher_id' => (int) $data['teacherId'],
            ],
        );

        return $this->find((int) $row->id) ?? throw new LogicException('Inserted course not found.');
    }

    /** @param array{name: string, schoolYear: int|string, teacherId: int|string} $data */
    public function update(int $id, array $data): ?Course
    {
        $affected = $this->db->update(
            'UPDATE course
             SET name = :name, school_year = :school_year, teacher_id = :teacher_id
             WHERE id = :id',
            [
                'id' => $id,
                'name' => $data['name'],
                'school_year' => (int) $data['schoolYear'],
                'teacher_id' => (int) $data['teacherId'],
            ],
        );

        return $affected === 0 ? null : $this->find($id);
    }

    /** Enrollments are removed by ON DELETE CASCADE. */
    public function delete(int $id): bool
    {
        return $this->db->delete('DELETE FROM course WHERE id = :id', ['id' => $id]) > 0;
    }

    /** Idempotent: enrolling an already-enrolled student is a no-op. */
    public function addStudent(int $courseId, int $studentId): void
    {
        $this->db->insert(
            'INSERT INTO course_student (course_id, student_id)
             VALUES (:course_id, :student_id)
             ON CONFLICT DO NOTHING',
            ['course_id' => $courseId, 'student_id' => $studentId],
        );
    }

    /** @return bool true if the student was enrolled and has been removed */
    public function removeStudent(int $courseId, int $studentId): bool
    {
        return $this->db->delete(
            'DELETE FROM course_student WHERE course_id = :course_id AND student_id = :student_id',
            ['course_id' => $courseId, 'student_id' => $studentId],
        ) > 0;
    }
}
