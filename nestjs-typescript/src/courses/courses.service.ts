import { Injectable, NotFoundException } from '@nestjs/common';
import { StudentRepository } from '../students/student.repository';
import { Course } from './course.model';
import { CourseRepository } from './course.repository';
import { CourseRequestDto } from './dto/course-request.dto';

@Injectable()
export class CoursesService {
  constructor(
    private readonly courses: CourseRepository,
    private readonly students: StudentRepository,
  ) {}

  findAll(): Promise<Course[]> {
    return this.courses.findAll();
  }

  async findById(id: number): Promise<Course> {
    const course = await this.courses.findById(id);
    if (!course) {
      throw new NotFoundException(`Course with id ${id} not found`);
    }
    return course;
  }

  async create(dto: CourseRequestDto): Promise<Course> {
    const id = await this.courses.insert(dto);
    return this.findById(id);
  }

  async update(id: number, dto: CourseRequestDto): Promise<Course> {
    if (!(await this.courses.update(id, dto))) {
      throw new NotFoundException(`Course with id ${id} not found`);
    }
    return this.findById(id);
  }

  async delete(id: number): Promise<void> {
    if (!(await this.courses.delete(id))) {
      throw new NotFoundException(`Course with id ${id} not found`);
    }
  }

  async addStudent(courseId: number, studentId: number): Promise<void> {
    if (!(await this.courses.exists(courseId))) {
      throw new NotFoundException(`Course with id ${courseId} not found`);
    }
    if (!(await this.students.exists(studentId))) {
      throw new NotFoundException(`Student with id ${studentId} not found`);
    }
    await this.courses.addStudent(courseId, studentId);
  }

  async removeStudent(courseId: number, studentId: number): Promise<void> {
    if (!(await this.courses.removeStudent(courseId, studentId))) {
      throw new NotFoundException(`Student ${studentId} is not enrolled in course ${courseId}`);
    }
  }
}
