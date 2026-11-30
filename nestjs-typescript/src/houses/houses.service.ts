import { Injectable, NotFoundException } from '@nestjs/common';
import { House } from './house.model';
import { HouseRepository } from './house.repository';

@Injectable()
export class HousesService {
  constructor(private readonly houses: HouseRepository) {}

  findAll(): Promise<House[]> {
    return this.houses.findAll();
  }

  async findById(id: number): Promise<House> {
    const house = await this.houses.findById(id);
    if (!house) {
      throw new NotFoundException(`House with id ${id} not found`);
    }
    return house;
  }
}
