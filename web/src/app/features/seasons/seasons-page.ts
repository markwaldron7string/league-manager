import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Season } from './season';
import { SeasonApi } from './season-api';
import { League } from '../leagues/league';
import { LeagueApi } from '../leagues/league-api';

@Component({
  imports: [DatePipe],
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

  ngOnInit(): void {
    this.leagueApi.getLeague(this.leagueId()).subscribe((league) => this.league.set(league));
    this.seasonApi.getSeasons(this.leagueId()).subscribe((seasons) => this.seasons.set(seasons));
  }
}
