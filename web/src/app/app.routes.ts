import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'leagues', pathMatch: 'full' },
  {
    path: 'leagues',
    loadComponent: () => import('./features/leagues/leagues-page').then((m) => m.LeaguesPage),
  },
  {
    path: 'leagues/:leagueId',
    loadComponent: () => import('./features/seasons/seasons-page').then((m) => m.SeasonsPage),
  },
  {
    path: 'leagues/:leagueId/seasons/:seasonId',
    loadComponent: () => import('./features/divisions/divisions-page').then((m) => m.DivisionsPage),
  },
];
