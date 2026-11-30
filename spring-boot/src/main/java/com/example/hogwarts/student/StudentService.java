package com.example.hogwarts.student;

import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.hogwarts.common.ResourceNotFoundException;

@Service
public class StudentService {

    private final StudentRepository studentRepository;

    public StudentService(StudentRepository studentRepository) {
        this.studentRepository = studentRepository;
    }

    @Transactional(readOnly = true)
    public List<Student> findAll() {
        return studentRepository.findAll();
    }

    @Transactional(readOnly = true)
    public Student findById(long id) {
        return studentRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Student", id));
    }

    @Transactional
    public Student create(StudentRequest request) {
        long id = studentRepository.insert(request);
        return findById(id);
    }

    @Transactional
    public Student update(long id, StudentRequest request) {
        if (studentRepository.update(id, request) == 0) {
            throw new ResourceNotFoundException("Student", id);
        }
        return findById(id);
    }

    @Transactional
    public void delete(long id) {
        if (studentRepository.deleteById(id) == 0) {
            throw new ResourceNotFoundException("Student", id);
        }
    }
}
