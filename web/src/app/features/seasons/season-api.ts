import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { CreateSeasonRequest, Season } from './season';

@Injectable({ providedIn: 'root' })
export class SeasonApi {
  private readonly http = inject(HttpClient);
  private readonly leaguesUrl = `${environment.apiBaseUrl}/api/v1/leagues`;

  getSeasons(leagueId: number): Observable<Season[]> {
    return this.http.get<Season[]>(`${this.leaguesUrl}/${leagueId}/seasons`);
  }

  getSeason(leagueId: number, id: number): Observable<Season> {
    return this.http.get<Season>(`${this.leaguesUrl}/${leagueId}/seasons/${id}`);
  }

  createSeason(leagueId: number, request: CreateSeasonRequest): Observable<Season> {
    return this.http.post<Season>(`${this.leaguesUrl}/${leagueId}/seasons`, request);
  }
}
