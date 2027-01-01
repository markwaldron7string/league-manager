export interface Division {
  id: number;
  seasonId: number;
  name: string;
}

export type DivisionSort = 'oldest' | 'newest' | 'nameAsc' | 'nameDesc';
