import { House } from '../houses/house.model';

export interface Student {
  id: number;
  name: string;
  house: House;
  schoolYear: number;
}
