import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from '../../../environments/environment';
import { CreateSeasonRequest, Season } from './season';
import { SeasonApi } from './season-api';

describe('SeasonApi', () => {
  let api: SeasonApi;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    api = TestBed.inject(SeasonApi);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('gets the seasons for a league from the API', () => {
    // Arrange
    const seasons: Season[] = [
      { id: 2, leagueId: 5, name: 'Fall 2027', startDate: '2027-09-01', endDate: '2027-11-15' },
      { id: 1, leagueId: 5, name: 'Spring 2027', startDate: '2027-03-01', endDate: '2027-06-01' },
    ];
    let result: Season[] | undefined;

    // Act
    api.getSeasons(5).subscribe((response) => (result = response));
    const request = httpTesting.expectOne(`${environment.apiBaseUrl}/api/v1/leagues/5/seasons`);
    request.flush(seasons);

    // Assert
    expect(request.request.method).toBe('GET');
    expect(result).toEqual(seasons);
  });

  it('gets one season in a league by id from the API', () => {
    // Arrange
    const season: Season = {
      id: 8,
      leagueId: 5,
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    };
    let result: Season | undefined;

    // Act
    api.getSeason(5, 8).subscribe((response) => (result = response));
    const request = httpTesting.expectOne(`${environment.apiBaseUrl}/api/v1/leagues/5/seasons/8`);
    request.flush(season);

    // Assert
    expect(request.request.method).toBe('GET');
    expect(result).toEqual(season);
  });

  it('posts a new season to the league and returns the created season', () => {
    // Arrange
    const newSeason: CreateSeasonRequest = {
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    };
    const createdSeason: Season = {
      id: 12,
      leagueId: 5,
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    };
    let result: Season | undefined;

    // Act
    api.createSeason(5, newSeason).subscribe((response) => (result = response));
    const request = httpTesting.expectOne(`${environment.apiBaseUrl}/api/v1/leagues/5/seasons`);
    request.flush(createdSeason, { status: 201, statusText: 'Created' });

    // Assert
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    });
    expect(result).toEqual(createdSeason);
  });
});
