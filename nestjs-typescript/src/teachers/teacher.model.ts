import { House } from '../houses/house.model';

export interface Teacher {
  id: number;
  name: string;
  house: House;
}
