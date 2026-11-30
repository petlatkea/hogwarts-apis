package com.example.hogwarts.course;

import java.util.List;

import com.example.hogwarts.student.Student;
import com.example.hogwarts.teacher.Teacher;

public record Course(Long id, String name, int schoolYear, Teacher teacher, List<Student> students) {

    public Course withStudents(List<Student> students) {
        return new Course(id, name, schoolYear, teacher, students);
    }
}
