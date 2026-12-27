export interface Season {
  id: number;
  leagueId: number;
  name: string;
  startDate: string;
  endDate: string;
}

export interface CreateSeasonRequest {
  name: string;
  startDate: string;
  endDate: string;
}
