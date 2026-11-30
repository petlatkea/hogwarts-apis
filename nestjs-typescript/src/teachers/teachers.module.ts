import { Module } from '@nestjs/common';
import { TeacherRepository } from './teacher.repository';
import { TeachersController } from './teachers.controller';
import { TeachersService } from './teachers.service';

@Module({
  controllers: [TeachersController],
  providers: [TeachersService, TeacherRepository],
})
export class TeachersModule {}
