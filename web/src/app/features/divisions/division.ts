export interface Division {
  id: number;
  seasonId: number;
  name: string;
}

export interface CreateDivisionRequest {
    name: string;
}

export type DivisionSort = 'oldest' | 'newest' | 'nameAsc' | 'nameDesc';
