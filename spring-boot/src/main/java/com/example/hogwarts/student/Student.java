package com.example.hogwarts.student;

import com.example.hogwarts.house.House;

public record Student(Long id, String name, House house, int schoolYear) {
}
