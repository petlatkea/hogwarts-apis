import { Injectable } from '@nestjs/common';
import { DatabaseService } from '../database/database.service';
import { HOUSE_COLUMNS, HouseColumns, toHouse } from '../houses/house.repository';
import { StudentRequestDto } from './dto/student-request.dto';
import { Student } from './student.model';

export type StudentRow = HouseColumns & { id: number; name: string; school_year: number };

/** Reused by the course repository, which joins students through course_student. */
export const STUDENT_COLUMNS = `s.id, s.name, s.school_year, ${HOUSE_COLUMNS}`;

export function toStudent(row: StudentRow): Student {
  return { id: row.id, name: row.name, house: toHouse(row), schoolYear: row.school_year };
}

const SELECT = `
  SELECT ${STUDENT_COLUMNS}
  FROM student s
  JOIN house h ON h.id = s.house_id`;

@Injectable()
export class StudentRepository {
  constructor(private readonly db: DatabaseService) {}

  async findAll(): Promise<Student[]> {
    const { rows } = await this.db.query<StudentRow>(`${SELECT} ORDER BY s.id`);
    return rows.map(toStudent);
  }

  async findById(id: number): Promise<Student | null> {
    const { rows } = await this.db.query<StudentRow>(`${SELECT} WHERE s.id = $1`, [id]);
    return rows.length > 0 ? toStudent(rows[0]) : null;
  }

  async exists(id: number): Promise<boolean> {
    const { rows } = await this.db.query('SELECT 1 FROM student WHERE id = $1', [id]);
    return rows.length > 0;
  }

  /** @returns the generated id */
  async insert(dto: StudentRequestDto): Promise<number> {
    const { rows } = await this.db.query<{ id: number }>(
      `INSERT INTO student (name, house_id, school_year)
       VALUES ($1, $2, $3)
       RETURNING id`,
      [dto.name, dto.houseId, dto.schoolYear],
    );
    return rows[0].id;
  }

  /** @returns false if the student does not exist */
  async update(id: number, dto: StudentRequestDto): Promise<boolean> {
    const result = await this.db.query(
      `UPDATE student
       SET name = $2, house_id = $3, school_year = $4
       WHERE id = $1`,
      [id, dto.name, dto.houseId, dto.schoolYear],
    );
    return (result.rowCount ?? 0) > 0;
  }

  /** @returns false if the student does not exist */
  async delete(id: number): Promise<boolean> {
    const result = await this.db.query('DELETE FROM student WHERE id = $1', [id]);
    return (result.rowCount ?? 0) > 0;
  }
}
