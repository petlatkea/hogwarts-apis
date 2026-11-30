import { Controller, Get, Param, ParseIntPipe } from '@nestjs/common';
import { House } from './house.model';
import { HousesService } from './houses.service';

@Controller('houses')
export class HousesController {
  constructor(private readonly houses: HousesService) {}

  @Get()
  findAll(): Promise<House[]> {
    return this.houses.findAll();
  }

  @Get(':id')
  findOne(@Param('id', ParseIntPipe) id: number): Promise<House> {
    return this.houses.findById(id);
  }
}
