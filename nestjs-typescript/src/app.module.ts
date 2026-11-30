import { Module } from '@nestjs/common';
import { ConfigModule } from '@nestjs/config';
import { APP_FILTER } from '@nestjs/core';
import { ProblemDetailsFilter } from './common/problem-details.filter';
import { CoursesModule } from './courses/courses.module';
import { DatabaseModule } from './database/database.module';
import { HousesModule } from './houses/houses.module';
import { StudentsModule } from './students/students.module';
import { TeachersModule } from './teachers/teachers.module';

@Module({
  imports: [
    ConfigModule.forRoot({
      isGlobal: true,
      // Paths are relative to the working directory (the project folder under `npm run ...`).
      // Real environment variables win; among files the first one wins, so the shared
      // repo-root .env takes precedence over a project-local one.
      envFilePath: ['../.env', '.env'],
    }),
    DatabaseModule,
    HousesModule,
    TeachersModule,
    StudentsModule,
    CoursesModule,
  ],
  providers: [{ provide: APP_FILTER, useClass: ProblemDetailsFilter }],
})
export class AppModule {}
