import { Student } from '../students/student.model';
import { Teacher } from '../teachers/teacher.model';

export interface Course {
  id: number;
  name: string;
  schoolYear: number;
  teacher: Teacher;
  students: Student[];
}
