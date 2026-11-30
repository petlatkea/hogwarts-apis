import { Injectable, NotFoundException } from '@nestjs/common';
import { TeacherRequestDto } from './dto/teacher-request.dto';
import { Teacher } from './teacher.model';
import { TeacherRepository } from './teacher.repository';

@Injectable()
export class TeachersService {
  constructor(private readonly teachers: TeacherRepository) {}

  findAll(): Promise<Teacher[]> {
    return this.teachers.findAll();
  }

  async findById(id: number): Promise<Teacher> {
    const teacher = await this.teachers.findById(id);
    if (!teacher) {
      throw new NotFoundException(`Teacher with id ${id} not found`);
    }
    return teacher;
  }

  async create(dto: TeacherRequestDto): Promise<Teacher> {
    const id = await this.teachers.insert(dto);
    return this.findById(id);
  }

  async update(id: number, dto: TeacherRequestDto): Promise<Teacher> {
    if (!(await this.teachers.update(id, dto))) {
      throw new NotFoundException(`Teacher with id ${id} not found`);
    }
    return this.findById(id);
  }

  async delete(id: number): Promise<void> {
    if (!(await this.teachers.delete(id))) {
      throw new NotFoundException(`Teacher with id ${id} not found`);
    }
  }
}
