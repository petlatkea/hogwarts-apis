package com.example.hogwarts.teacher;

import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.hogwarts.common.ResourceNotFoundException;

@Service
public class TeacherService {

    private final TeacherRepository teacherRepository;

    public TeacherService(TeacherRepository teacherRepository) {
        this.teacherRepository = teacherRepository;
    }

    @Transactional(readOnly = true)
    public List<Teacher> findAll() {
        return teacherRepository.findAll();
    }

    @Transactional(readOnly = true)
    public Teacher findById(long id) {
        return teacherRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("Teacher", id));
    }

    @Transactional
    public Teacher create(TeacherRequest request) {
        long id = teacherRepository.insert(request);
        return findById(id);
    }

    @Transactional
    public Teacher update(long id, TeacherRequest request) {
        if (teacherRepository.update(id, request) == 0) {
            throw new ResourceNotFoundException("Teacher", id);
        }
        return findById(id);
    }

    @Transactional
    public void delete(long id) {
        if (teacherRepository.deleteById(id) == 0) {
            throw new ResourceNotFoundException("Teacher", id);
        }
    }
}
