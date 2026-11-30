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
import { TeacherRequestDto } from './dto/teacher-request.dto';
import { Teacher } from './teacher.model';
import { TeachersService } from './teachers.service';

@Controller('teachers')
export class TeachersController {
  constructor(private readonly teachers: TeachersService) {}

  @Get()
  findAll(): Promise<Teacher[]> {
    return this.teachers.findAll();
  }

  @Get(':id')
  findOne(@Param('id', ParseIntPipe) id: number): Promise<Teacher> {
    return this.teachers.findById(id);
  }

  @Post() // 201 by default
  async create(
    @Body() dto: TeacherRequestDto,
    @Res({ passthrough: true }) res: Response,
  ): Promise<Teacher> {
    const created = await this.teachers.create(dto);
    res.setHeader('Location', `/api/teachers/${created.id}`);
    return created;
  }

  @Put(':id')
  update(@Param('id', ParseIntPipe) id: number, @Body() dto: TeacherRequestDto): Promise<Teacher> {
    return this.teachers.update(id, dto);
  }

  @Delete(':id')
  @HttpCode(204)
  remove(@Param('id', ParseIntPipe) id: number): Promise<void> {
    return this.teachers.delete(id);
  }
}
