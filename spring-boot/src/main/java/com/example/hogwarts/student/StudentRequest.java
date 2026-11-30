package com.example.hogwarts.student;

import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

public record StudentRequest(
        @NotBlank String name,
        @NotNull Long houseId,
        @NotNull @Min(1) @Max(7) Integer schoolYear) {
}
