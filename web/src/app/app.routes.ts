import { Routes } from '@angular/router';
import { LeaguesPage } from './features/leagues/leagues-page';
import { SeasonsPage } from './features/seasons/seasons-page';

export const routes: Routes = [
  { path: '', redirectTo: 'leagues', pathMatch: 'full' },
  { path: 'leagues', component: LeaguesPage },
  { path: 'leagues/:leagueId', component: SeasonsPage },
];
