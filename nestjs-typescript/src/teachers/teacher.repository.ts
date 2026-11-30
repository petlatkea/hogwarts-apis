import { Injectable } from '@nestjs/common';
import { DatabaseService } from '../database/database.service';
import { HOUSE_COLUMNS, HouseColumns, toHouse } from '../houses/house.repository';
import { TeacherRequestDto } from './dto/teacher-request.dto';
import { Teacher } from './teacher.model';

type TeacherRow = HouseColumns & { id: number; name: string };

const SELECT = `
  SELECT t.id, t.name, ${HOUSE_COLUMNS}
  FROM teacher t
  JOIN house h ON h.id = t.house_id`;

function toTeacher(row: TeacherRow): Teacher {
  return { id: row.id, name: row.name, house: toHouse(row) };
}

@Injectable()
export class TeacherRepository {
  constructor(private readonly db: DatabaseService) {}

  async findAll(): Promise<Teacher[]> {
    const { rows } = await this.db.query<TeacherRow>(`${SELECT} ORDER BY t.id`);
    return rows.map(toTeacher);
  }

  async findById(id: number): Promise<Teacher | null> {
    const { rows } = await this.db.query<TeacherRow>(`${SELECT} WHERE t.id = $1`, [id]);
    return rows.length > 0 ? toTeacher(rows[0]) : null;
  }

  /** @returns the generated id */
  async insert(dto: TeacherRequestDto): Promise<number> {
    const { rows } = await this.db.query<{ id: number }>(
      `INSERT INTO teacher (name, house_id)
       VALUES ($1, $2)
       RETURNING id`,
      [dto.name, dto.houseId],
    );
    return rows[0].id;
  }

  /** @returns false if the teacher does not exist */
  async update(id: number, dto: TeacherRequestDto): Promise<boolean> {
    const result = await this.db.query(
      `UPDATE teacher
       SET name = $2, house_id = $3
       WHERE id = $1`,
      [id, dto.name, dto.houseId],
    );
    return (result.rowCount ?? 0) > 0;
  }

  /** @returns false if the teacher does not exist */
  async delete(id: number): Promise<boolean> {
    const result = await this.db.query('DELETE FROM teacher WHERE id = $1', [id]);
    return (result.rowCount ?? 0) > 0;
  }
}
