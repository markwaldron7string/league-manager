import { Component, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { 
  AbstractControl,
  FormControl, 
  FormGroup,
  FormGroupDirective,
  ReactiveFormsModule, 
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { notBlank } from '../../shared/not-blank';
import { CreateSeasonRequest, Season } from './season';
import { SeasonApi } from './season-api';
import { League } from '../leagues/league';
import { LeagueApi } from '../leagues/league-api';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButton } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { forkJoin } from 'rxjs';
import { problemDetail } from '../../shared/problem-detail';
import { RouterLink } from '@angular/router';

function endAfterStart(
  form: AbstractControl<Partial<CreateSeasonRequest>>,
): ValidationErrors | null {
  const { startDate, endDate } = form.value;

  if (!startDate || !endDate) {
    return null;
  }

  return endDate <= startDate ? { endNotAfterStart: true } : null;
}

const endDateErrorMatcher: ErrorStateMatcher = {
  isErrorState(control, form) {
    const hasError = control?.invalid || form?.hasError('endNotAfterStart');
    const shouldShow = control?.touched || form?.submitted;
    return !!(hasError && shouldShow);
  },
};

@Component({
  imports: [
    DatePipe,
    MatButton,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
    RouterLink,
  ],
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
  protected readonly createError = signal<string | undefined>(undefined);

  protected readonly form = new FormGroup({
    name: new FormControl('', { 
      nonNullable: true,
      validators: [notBlank, Validators.maxLength(100)],
    }),
    startDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    endDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  }, { validators: [endAfterStart] });

  protected readonly endDateErrorMatcher = endDateErrorMatcher;

  ngOnInit(): void {
    this.loadPage();
  }

  protected createSeason(formDirective: FormGroupDirective): void {
    this.createError.set(undefined);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request: CreateSeasonRequest = this.form.getRawValue();

    this.seasonApi.createSeason(this.leagueId(), request).subscribe({
      next: () => {
        formDirective.resetForm();
        this.loadPage();
      },
      error: (error: HttpErrorResponse) => {
        this.createError.set(problemDetail(error) ?? 'The season could not be created.');
      },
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
