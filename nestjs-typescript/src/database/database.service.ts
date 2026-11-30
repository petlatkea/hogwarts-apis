import { Injectable, OnModuleDestroy } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { Pool, QueryResult, QueryResultRow, types } from 'pg';

@Injectable()
export class DatabaseService implements OnModuleDestroy {
  private readonly pool: Pool;

  constructor(config: ConfigService) {
    // node-postgres returns bigint (int8) as strings by default; ids here are far below 2^53.
    types.setTypeParser(types.builtins.INT8, (value: string) => Number.parseInt(value, 10));

    this.pool = new Pool({
      host: config.get<string>('DB_HOST', 'localhost'),
      port: Number(config.get('DB_PORT') ?? 5432),
      database: config.get<string>('DB_NAME', 'hogwarts'),
      user: config.get<string>('DB_USER', 'hogwarts'),
      password: config.get<string>('DB_PASSWORD', 'hogwarts'),
    });
  }

  query<T extends QueryResultRow>(text: string, params: unknown[] = []): Promise<QueryResult<T>> {
    return this.pool.query<T>(text, params);
  }

  async onModuleDestroy(): Promise<void> {
    await this.pool.end();
  }
}
