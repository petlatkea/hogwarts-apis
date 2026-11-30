import { Injectable, NotFoundException } from '@nestjs/common';
import { StudentRequestDto } from './dto/student-request.dto';
import { Student } from './student.model';
import { StudentRepository } from './student.repository';

@Injectable()
export class StudentsService {
  constructor(private readonly students: StudentRepository) {}

  findAll(): Promise<Student[]> {
    return this.students.findAll();
  }

  async findById(id: number): Promise<Student> {
    const student = await this.students.findById(id);
    if (!student) {
      throw new NotFoundException(`Student with id ${id} not found`);
    }
    return student;
  }

  async create(dto: StudentRequestDto): Promise<Student> {
    const id = await this.students.insert(dto);
    return this.findById(id);
  }

  async update(id: number, dto: StudentRequestDto): Promise<Student> {
    if (!(await this.students.update(id, dto))) {
      throw new NotFoundException(`Student with id ${id} not found`);
    }
    return this.findById(id);
  }

  async delete(id: number): Promise<void> {
    if (!(await this.students.delete(id))) {
      throw new NotFoundException(`Student with id ${id} not found`);
    }
  }
}
