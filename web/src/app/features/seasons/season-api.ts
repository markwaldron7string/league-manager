import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Season } from './season';

@Injectable({ providedIn: 'root' })
export class SeasonApi {
  private readonly http = inject(HttpClient);
  private readonly leaguesUrl = `${environment.apiBaseUrl}/api/v1/leagues`;

  getSeasons(leagueId: number): Observable<Season[]> {
    return this.http.get<Season[]>(`${this.leaguesUrl}/${leagueId}/seasons`);
  }
}
