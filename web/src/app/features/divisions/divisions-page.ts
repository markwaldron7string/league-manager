import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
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
import { RouterLink } from '@angular/router';
import { forkJoin, Subscription } from 'rxjs';

import { notBlank } from '../../shared/not-blank';
import { problemDetail } from '../../shared/problem-detail';
import { Season } from '../seasons/season';
import { SeasonApi } from '../seasons/season-api';
import { CreateDivisionRequest, Division, DivisionSort } from './division';
import { DivisionApi } from './division-api';

@Component({
  imports: [MatButton, MatFormFieldModule, MatInputModule, ReactiveFormsModule, RouterLink],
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
  protected readonly loadError = signal<string | undefined>(undefined);
  protected readonly createError = signal<string | undefined>(undefined);

  protected readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [notBlank, Validators.maxLength(100)],
    }),
  });

  protected readonly sortOptions: { value: DivisionSort; label: string }[] = [
    { value: 'oldest', label: 'Oldest first' },
    { value: 'newest', label: 'Newest first' },
    { value: 'nameAsc', label: 'Name A to Z' },
    { value: 'nameDesc', label: 'Name Z to A' },
  ];
  protected readonly sort = new FormControl<DivisionSort>('oldest', { nonNullable: true });

  private currentLoad?: Subscription;

  ngOnInit(): void {
    this.loadPage();
    this.sort.valueChanges.subscribe(() => this.loadPage());
  }

  protected createDivision(formDirective: FormGroupDirective): void {
    this.createError.set(undefined);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: CreateDivisionRequest = this.form.getRawValue();

    this.divisionApi.createDivision(this.leagueId(), this.seasonId(), request).subscribe({
      next: () => {
        formDirective.resetForm();
        this.loadPage();
      },
      error: (error: HttpErrorResponse) => {
        this.createError.set(problemDetail(error) ?? 'The division could not be created.');
      },
    });
  }

  private loadPage(): void {
    const leagueId = this.leagueId();
    const seasonId = this.seasonId();

    this.loadError.set(undefined);

    this.currentLoad?.unsubscribe();
    this.currentLoad = forkJoin({
      season: this.seasonApi.getSeason(leagueId, seasonId),
      divisions: this.divisionApi.getDivisions(leagueId, seasonId, this.sort.value),
    }).subscribe({
      next: ({ season, divisions }) => {
        this.season.set(season);
        this.divisions.set(divisions);
      },
      error: (error: HttpErrorResponse) => {
        this.divisions.set(undefined);
        this.loadError.set(problemDetail(error) ?? 'The divisions could not be loaded.');
      },
    });
  }
}
