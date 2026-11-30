package com.example.hogwarts.course;

import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.hogwarts.common.ResourceNotFoundException;
import com.example.hogwarts.student.StudentRepository;

@Service
public class CourseService {

    private final CourseRepository courseRepository;
    private final StudentRepository studentRepository;

    public CourseService(CourseRepository courseRepository, StudentRepository studentRepository) {
        this.courseRepository = courseRepository;
        this.studentRepository = studentRepository;
    }

    @Transactional(readOnly = true)
    public List<Course> findAll() {
        return courseRepository.findAll();
    }

    @Transactional(readOnly = true)
    public Course findById(long id) {
        return courseRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Course", id));
    }

    @Transactional
    public Course create(CourseRequest request) {
        long id = courseRepository.insert(request);
        return findById(id);
    }

    @Transactional
    public Course update(long id, CourseRequest request) {
        if (courseRepository.update(id, request) == 0) {
            throw new ResourceNotFoundException("Course", id);
        }
        return findById(id);
    }

    @Transactional
    public void delete(long id) {
        if (courseRepository.deleteById(id) == 0) {
            throw new ResourceNotFoundException("Course", id);
        }
    }

    @Transactional
    public void addStudent(long courseId, long studentId) {
        if (!courseRepository.existsById(courseId)) {
            throw new ResourceNotFoundException("Course", courseId);
        }
        if (!studentRepository.existsById(studentId)) {
            throw new ResourceNotFoundException("Student", studentId);
        }
        courseRepository.addStudent(courseId, studentId);
    }

    @Transactional
    public void removeStudent(long courseId, long studentId) {
        if (courseRepository.removeStudent(courseId, studentId) == 0) {
            throw new ResourceNotFoundException("Enrollment of student %d in course".formatted(studentId), courseId);
        }
    }
}
