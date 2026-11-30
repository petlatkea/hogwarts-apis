import {
  Body,
  Controller,
  Delete,
  Get,
  HttpCode,
  Param,
  ParseIntPipe,
  Post,
  Put,
  Res,
} from '@nestjs/common';
import type { Response } from 'express';
import { StudentRequestDto } from './dto/student-request.dto';
import { Student } from './student.model';
import { StudentsService } from './students.service';

@Controller('students')
export class StudentsController {
  constructor(private readonly students: StudentsService) {}

  @Get()
  findAll(): Promise<Student[]> {
    return this.students.findAll();
  }

  @Get(':id')
  findOne(@Param('id', ParseIntPipe) id: number): Promise<Student> {
    return this.students.findById(id);
  }

  @Post() // 201 by default
  async create(
    @Body() dto: StudentRequestDto,
    @Res({ passthrough: true }) res: Response,
  ): Promise<Student> {
    const created = await this.students.create(dto);
    res.setHeader('Location', `/api/students/${created.id}`);
    return created;
  }

  @Put(':id')
  update(@Param('id', ParseIntPipe) id: number, @Body() dto: StudentRequestDto): Promise<Student> {
    return this.students.update(id, dto);
  }

  @Delete(':id')
  @HttpCode(204)
  remove(@Param('id', ParseIntPipe) id: number): Promise<void> {
    return this.students.delete(id);
  }
}
