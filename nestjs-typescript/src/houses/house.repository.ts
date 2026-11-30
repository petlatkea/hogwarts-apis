import { Injectable } from '@nestjs/common';
import { DatabaseService } from '../database/database.service';
import { House } from './house.model';

/** Column list with aliases, reusable by queries that join the house table (alias "h"). */
export const HOUSE_COLUMNS = 'h.id AS house_id, h.name AS house_name, h.founder, h.color1, h.color2';

export type HouseColumns = {
  house_id: number;
  house_name: string;
  founder: string;
  color1: string;
  color2: string;
};

export function toHouse(row: HouseColumns): House {
  return {
    id: row.house_id,
    name: row.house_name,
    founder: row.founder,
    color1: row.color1,
    color2: row.color2,
  };
}

@Injectable()
export class HouseRepository {
  constructor(private readonly db: DatabaseService) {}

  async findAll(): Promise<House[]> {
    const { rows } = await this.db.query<HouseColumns>(
      `SELECT ${HOUSE_COLUMNS} FROM house h ORDER BY h.id`,
    );
    return rows.map(toHouse);
  }

  async findById(id: number): Promise<House | null> {
    const { rows } = await this.db.query<HouseColumns>(
      `SELECT ${HOUSE_COLUMNS} FROM house h WHERE h.id = $1`,
      [id],
    );
    return rows.length > 0 ? toHouse(rows[0]) : null;
  }
}
