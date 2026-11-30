import { Module } from '@nestjs/common';
import { StudentRepository } from './student.repository';
import { StudentsController } from './students.controller';
import { StudentsService } from './students.service';

@Module({
  controllers: [StudentsController],
  providers: [StudentsService, StudentRepository],
  exports: [StudentRepository], // CoursesService checks that a student exists before enrolling
})
export class StudentsModule {}
