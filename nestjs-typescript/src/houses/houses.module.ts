import { Module } from '@nestjs/common';
import { HouseRepository } from './house.repository';
import { HousesController } from './houses.controller';
import { HousesService } from './houses.service';

@Module({
  controllers: [HousesController],
  providers: [HousesService, HouseRepository],
})
export class HousesModule {}
