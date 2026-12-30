import { Component, inject, OnInit, signal } from '@angular/core';
import { notBlank } from '../../shared/not-blank';
import {
  FormControl,
  FormGroup,
  FormGroupDirective,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';

import { MatButton } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { HttpErrorResponse } from '@angular/common/http';
import { CreateLeagueRequest, League } from './league';
import { LeagueApi } from './league-api';
import { problemDetail } from '../../shared/problem-detail';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-leagues-page',
  imports: [MatButton, MatFormFieldModule, MatInputModule, ReactiveFormsModule, RouterLink],
  templateUrl: './leagues-page.html',
  styleUrl: './leagues-page.scss',
})
export class LeaguesPage implements OnInit {
  private readonly leagueApi = inject(LeagueApi);

  protected readonly leagues = signal<League[] | undefined>(undefined);

  protected readonly createError = signal<string | undefined>(undefined);

  protected readonly loadError = signal<string | undefined>(undefined);

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [notBlank, Validators.maxLength(100)],
    }),
  });

  ngOnInit(): void {
    this.loadLeagues();
  }

  protected createLeague(formDirective: FormGroupDirective): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: CreateLeagueRequest = this.form.getRawValue();
    this.createError.set(undefined);

    this.leagueApi.createLeague(request).subscribe({
      next: () => {
        formDirective.resetForm();
        this.loadLeagues();
      },
      error: (error: HttpErrorResponse) => {
        this.createError.set(problemDetail(error) ?? 'The league could not be created.');
      },
    });
  }

  private loadLeagues(): void {
    this.leagueApi.getLeagues().subscribe({
      next: (leagues) => {
        this.loadError.set(undefined);
        this.leagues.set(leagues);
      },
      error: (error: HttpErrorResponse) => {
        this.loadError.set(problemDetail(error) ?? 'The leagues could not be loaded.');
      },
    });
  }
}
