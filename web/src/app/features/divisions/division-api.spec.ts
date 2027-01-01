import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from '../../../environments/environment';
import { CreateDivisionRequest, Division } from './division';
import { DivisionApi } from './division-api';

describe('DivisionApi', () => {
  let api: DivisionApi;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    api = TestBed.inject(DivisionApi);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('gets the divisions for a season from the API in the chosen order', () => {
    // Arrange
    const divisions: Division[] = [
      { id: 2, seasonId: 8, name: 'U10' },
      { id: 1, seasonId: 8, name: 'U8' },
    ];
    let result: Division[] | undefined;

    // Act
    api.getDivisions(5, 8, 'nameAsc').subscribe((response) => (result = response));
    const request = httpTesting.expectOne(
      `${environment.apiBaseUrl}/api/v1/leagues/5/seasons/8/divisions?sort=nameAsc`,
    );
    request.flush(divisions);

    // Assert
    expect(request.request.method).toBe('GET');
    expect(result).toEqual(divisions);
  });

  it('posts a new division to the season and returns the created division', () => {
    // Arrange
    const newDivision: CreateDivisionRequest = { name: 'U9' };
    const createdDivision: Division = { id: 12, seasonId: 8, name: 'U9' };
    let result: Division | undefined;

    // Act
    api.createDivision(5, 8, newDivision).subscribe((response) => (result = response));
    const request = httpTesting.expectOne(
      `${environment.apiBaseUrl}/api/v1/leagues/5/seasons/8/divisions`,
    );
    request.flush(createdDivision, { status: 201, statusText: 'Created' });

    // Assert
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ name: 'U9' });
    expect(result).toEqual(createdDivision);
  });
});
