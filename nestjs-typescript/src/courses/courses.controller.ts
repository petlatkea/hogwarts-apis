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
import { Course } from './course.model';
import { CoursesService } from './courses.service';
import { CourseRequestDto } from './dto/course-request.dto';

@Controller('courses')
export class CoursesController {
  constructor(private readonly courses: CoursesService) {}

  @Get()
  findAll(): Promise<Course[]> {
    return this.courses.findAll();
  }

  @Get(':id')
  findOne(@Param('id', ParseIntPipe) id: number): Promise<Course> {
    return this.courses.findById(id);
  }

  @Post() // 201 by default
  async create(
    @Body() dto: CourseRequestDto,
    @Res({ passthrough: true }) res: Response,
  ): Promise<Course> {
    const created = await this.courses.create(dto);
    res.setHeader('Location', `/api/courses/${created.id}`);
    return created;
  }

  @Put(':id')
  update(@Param('id', ParseIntPipe) id: number, @Body() dto: CourseRequestDto): Promise<Course> {
    return this.courses.update(id, dto);
  }

  @Delete(':id')
  @HttpCode(204)
  remove(@Param('id', ParseIntPipe) id: number): Promise<void> {
    return this.courses.delete(id);
  }

  @Put(':courseId/students/:studentId')
  @HttpCode(204)
  addStudent(
    @Param('courseId', ParseIntPipe) courseId: number,
    @Param('studentId', ParseIntPipe) studentId: number,
  ): Promise<void> {
    return this.courses.addStudent(courseId, studentId);
  }

  @Delete(':courseId/students/:studentId')
  @HttpCode(204)
  removeStudent(
    @Param('courseId', ParseIntPipe) courseId: number,
    @Param('studentId', ParseIntPipe) studentId: number,
  ): Promise<void> {
    return this.courses.removeStudent(courseId, studentId);
  }
}
