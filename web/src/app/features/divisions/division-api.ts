import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Division, DivisionSort } from './division';

@Injectable({ providedIn: 'root' })
export class DivisionApi {
  private readonly http = inject(HttpClient);
  private readonly leaguesUrl = `${environment.apiBaseUrl}/api/v1/leagues`;

  getDivisions(leagueId: number, seasonId: number, sort: DivisionSort): Observable<Division[]> {
    return this.http.get<Division[]>(
      `${this.leaguesUrl}/${leagueId}/seasons/${seasonId}/divisions`,
      { params: { sort } },
    );
  }
}
