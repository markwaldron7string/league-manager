import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CreateSeasonRequest, Season } from './season';
import { SeasonApi } from './season-api';
import { League } from '../leagues/league';
import { LeagueApi } from '../leagues/league-api';
import { HttpErrorResponse } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { problemDetail } from '../../shared/problem-detail';
import { RouterLink } from '@angular/router';

@Component({
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  selector: 'app-seasons-page',
  styleUrl: './seasons-page.scss',
  templateUrl: './seasons-page.html',
})
export class SeasonsPage implements OnInit {
  private readonly leagueApi = inject(LeagueApi);
  private readonly seasonApi = inject(SeasonApi);

  readonly leagueId = input.required({ transform: numberAttribute });

  protected readonly league = signal<League | undefined>(undefined);
  protected readonly seasons = signal<Season[] | undefined>(undefined);
  protected readonly loadError = signal<string | undefined>(undefined);

  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true }),
    startDate: new FormControl('', { nonNullable: true }),
    endDate: new FormControl('', { nonNullable: true }),
  });

  ngOnInit(): void {
    this.loadPage();
  }

  protected createSeason(): void {
    const request: CreateSeasonRequest = this.form.getRawValue();

    this.seasonApi.createSeason(this.leagueId(), request).subscribe(() => {
      this.form.reset();
      this.loadPage();
    });
  }

  private loadPage(): void {
    const leagueId = this.leagueId();
    this.loadError.set(undefined);

    forkJoin({
      league: this.leagueApi.getLeague(leagueId),
      seasons: this.seasonApi.getSeasons(leagueId),
    }).subscribe({
      next: ({ league, seasons }) => {
        this.league.set(league);
        this.seasons.set(seasons);
      },
      error: (error: HttpErrorResponse) => {
        this.loadError.set(problemDetail(error) ?? 'The seasons could not be loaded.');
      },
    });
  }
}
