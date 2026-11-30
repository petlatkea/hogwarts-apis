package com.example.hogwarts.teacher;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

public record TeacherRequest(
        @NotBlank String name,
        @NotNull Long houseId) {
}
