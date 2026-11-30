import { Injectable } from '@nestjs/common';
import { DatabaseService } from '../database/database.service';
import { HOUSE_COLUMNS, HouseColumns, toHouse } from '../houses/house.repository';
import { STUDENT_COLUMNS, StudentRow, toStudent } from '../students/student.repository';
import { Student } from '../students/student.model';
import { Course } from './course.model';
import { CourseRequestDto } from './dto/course-request.dto';

type CourseRow = HouseColumns & {
  id: number;
  name: string;
  school_year: number;
  teacher_id: number;
  teacher_name: string;
};

type EnrollmentRow = StudentRow & { course_id: number };

const SELECT_COURSE = `
  SELECT c.id, c.name, c.school_year,
         t.id AS teacher_id, t.name AS teacher_name,
         ${HOUSE_COLUMNS}
  FROM course c
  JOIN teacher t ON t.id = c.teacher_id
  JOIN house h   ON h.id = t.house_id`;

const SELECT_ENROLLED_STUDENTS = `
  SELECT cs.course_id, ${STUDENT_COLUMNS}
  FROM course_student cs
  JOIN student s ON s.id = cs.student_id
  JOIN house h   ON h.id = s.house_id`;

function toCourse(row: CourseRow, students: Student[]): Course {
  return {
    id: row.id,
    name: row.name,
    schoolYear: row.school_year,
    teacher: { id: row.teacher_id, name: row.teacher_name, house: toHouse(row) },
    students,
  };
}

@Injectable()
export class CourseRepository {
  constructor(private readonly db: DatabaseService) {}

  /** Two queries (courses, then all enrollments) instead of one per course. */
  async findAll(): Promise<Course[]> {
    const courses = await this.db.query<CourseRow>(`${SELECT_COURSE} ORDER BY c.id`);
    const enrollments = await this.db.query<EnrollmentRow>(
      `${SELECT_ENROLLED_STUDENTS} ORDER BY s.name`,
    );

    const studentsByCourse = new Map<number, Student[]>();
    for (const row of enrollments.rows) {
      const list = studentsByCourse.get(row.course_id) ?? [];
      list.push(toStudent(row));
      studentsByCourse.set(row.course_id, list);
    }

    return courses.rows.map((row) => toCourse(row, studentsByCourse.get(row.id) ?? []));
  }

  async findById(id: number): Promise<Course | null> {
    const courses = await this.db.query<CourseRow>(`${SELECT_COURSE} WHERE c.id = $1`, [id]);
    if (courses.rows.length === 0) {
      return null;
    }

    const enrollments = await this.db.query<EnrollmentRow>(
      `${SELECT_ENROLLED_STUDENTS} WHERE cs.course_id = $1 ORDER BY s.name`,
      [id],
    );
    return toCourse(courses.rows[0], enrollments.rows.map(toStudent));
  }

  async exists(id: number): Promise<boolean> {
    const { rows } = await this.db.query('SELECT 1 FROM course WHERE id = $1', [id]);
    return rows.length > 0;
  }

  /** @returns the generated id */
  async insert(dto: CourseRequestDto): Promise<number> {
    const { rows } = await this.db.query<{ id: number }>(
      `INSERT INTO course (name, school_year, teacher_id)
       VALUES ($1, $2, $3)
       RETURNING id`,
      [dto.name, dto.schoolYear, dto.teacherId],
    );
    return rows[0].id;
  }

  /** @returns false if the course does not exist */
  async update(id: number, dto: CourseRequestDto): Promise<boolean> {
    const result = await this.db.query(
      `UPDATE course
       SET name = $2, school_year = $3, teacher_id = $4
       WHERE id = $1`,
      [id, dto.name, dto.schoolYear, dto.teacherId],
    );
    return (result.rowCount ?? 0) > 0;
  }

  /** Enrollments are removed by ON DELETE CASCADE. @returns false if the course does not exist */
  async delete(id: number): Promise<boolean> {
    const result = await this.db.query('DELETE FROM course WHERE id = $1', [id]);
    return (result.rowCount ?? 0) > 0;
  }

  /** Idempotent: enrolling an already-enrolled student is a no-op. */
  async addStudent(courseId: number, studentId: number): Promise<void> {
    await this.db.query(
      `INSERT INTO course_student (course_id, student_id)
       VALUES ($1, $2)
       ON CONFLICT DO NOTHING`,
      [courseId, studentId],
    );
  }

  /** @returns false if the student was not enrolled */
  async removeStudent(courseId: number, studentId: number): Promise<boolean> {
    const result = await this.db.query(
      'DELETE FROM course_student WHERE course_id = $1 AND student_id = $2',
      [courseId, studentId],
    );
    return (result.rowCount ?? 0) > 0;
  }
}
