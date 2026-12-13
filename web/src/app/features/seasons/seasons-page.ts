import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';

import { League } from '../leagues/league';
import { LeagueApi } from '../leagues/league-api';

@Component({
  imports: [],
  selector: 'app-seasons-page',
  styleUrl: './seasons-page.scss',
  templateUrl: './seasons-page.html',
})
export class SeasonsPage implements OnInit {
  private readonly leagueApi = inject(LeagueApi);

  readonly leagueId = input.required({ transform: numberAttribute });

  protected readonly league = signal<League | undefined>(undefined);

  ngOnInit(): void {
    this.leagueApi.getLeague(this.leagueId()).subscribe((league) => this.league.set(league));
  }
}
