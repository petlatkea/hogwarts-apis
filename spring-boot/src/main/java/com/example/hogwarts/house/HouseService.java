package com.example.hogwarts.house;

import java.util.List;

import org.springframework.stereotype.Service;

import com.example.hogwarts.common.ResourceNotFoundException;

@Service
public class HouseService {

    private final HouseRepository houseRepository;

    public HouseService(HouseRepository houseRepository) {
        this.houseRepository = houseRepository;
    }

    public List<House> findAll() {
        return houseRepository.findAll();
    }

    public House findById(long id) {
        return houseRepository.findById(id)
                .orElseThrow(() -> new ResourceNotFoundException("House", id));
    }
}
