import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { forkJoin } from 'rxjs';

import { Season } from '../seasons/season';
import { SeasonApi } from '../seasons/season-api';
import { Division } from './division';
import { DivisionApi } from './division-api';

@Component({
  imports: [],
  selector: 'app-divisions-page',
  styleUrl: './divisions-page.scss',
  templateUrl: './divisions-page.html',
})
export class DivisionsPage implements OnInit {
  private readonly seasonApi = inject(SeasonApi);
  private readonly divisionApi = inject(DivisionApi);

  readonly leagueId = input.required({ transform: numberAttribute });
  readonly seasonId = input.required({ transform: numberAttribute });

  protected readonly season = signal<Season | undefined>(undefined);
  protected readonly divisions = signal<Division[] | undefined>(undefined);

  ngOnInit(): void {
    this.loadPage();
  }

  private loadPage(): void {
    const leagueId = this.leagueId();
    const seasonId = this.seasonId();

    forkJoin({
      season: this.seasonApi.getSeason(leagueId, seasonId),
      divisions: this.divisionApi.getDivisions(leagueId, seasonId, 'oldest'),
    }).subscribe(({ season, divisions }) => {
      this.season.set(season);
      this.divisions.set(divisions);
    });
  }
}
