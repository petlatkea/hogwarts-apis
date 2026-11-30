package com.example.hogwarts.house;

import java.util.List;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/api/houses")
public class HouseController {

    private final HouseService houseService;

    public HouseController(HouseService houseService) {
        this.houseService = houseService;
    }

    @GetMapping
    public List<House> findAll() {
        return houseService.findAll();
    }

    @GetMapping("/{id}")
    public House findById(@PathVariable long id) {
        return houseService.findById(id);
    }
}
