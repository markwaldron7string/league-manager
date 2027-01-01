import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';

import { Season } from '../seasons/season';
import { SeasonApi } from '../seasons/season-api';
import { Division, DivisionSort } from './division';
import { DivisionApi } from './division-api';
import { DivisionsPage } from './divisions-page';

describe('DivisionsPage', () => {
  const season: Season = {
    id: 8,
    leagueId: 5,
    name: 'Spring 2027',
    startDate: '2027-03-01',
    endDate: '2027-06-01',
  };

  async function renderPage(
    fakeSeasonApi: Partial<SeasonApi>,
    fakeDivisionApi: Partial<DivisionApi>,
  ) {
    TestBed.configureTestingModule({
      imports: [DivisionsPage],
      providers: [
        provideRouter([]),
        { provide: SeasonApi, useValue: fakeSeasonApi },
        { provide: DivisionApi, useValue: fakeDivisionApi },
      ],
    });

    const fixture = TestBed.createComponent(DivisionsPage);
    fixture.componentRef.setInput('leagueId', '5');
    fixture.componentRef.setInput('seasonId', '8');
    await fixture.whenStable();
    return fixture;
  }

  it('shows the season name as the heading', async () => {
    // Arrange
    const getSeason = vi.fn().mockReturnValue(of(season));

    // Act
    const fixture = await renderPage({ getSeason }, { getDivisions: () => of([]) });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(page.querySelector('h1')?.textContent?.trim()).toBe('Spring 2027');
    expect(getSeason).toHaveBeenCalledWith(5, 8);
  });

  it('lists the divisions oldest first when it opens', async () => {
    // Arrange
    const divisions: Division[] = [
      { id: 3, seasonId: 8, name: 'U8' },
      { id: 1, seasonId: 8, name: 'U12' },
      { id: 2, seasonId: 8, name: 'U10' },
    ];
    const getDivisions = vi.fn().mockReturnValue(of(divisions));

    // Act
    const fixture = await renderPage({ getSeason: () => of(season) }, { getDivisions });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(listedNames(page)).toEqual(['U8', 'U12', 'U10']);
    expect(getDivisions).toHaveBeenCalledWith(5, 8, 'oldest');
  });

  it('offers four sort options, with oldest first selected', async () => {
    // Act
    const fixture = await renderPage(
      { getSeason: () => of(season) },
      { getDivisions: () => of([]) },
    );

    // Assert
    const select = findSortSelect(fixture.nativeElement);
    expect(Array.from(select.options).map((option) => option.text.trim())).toEqual([
      'Oldest first',
      'Newest first',
      'Name A to Z',
      'Name Z to A',
    ]);
    expect(select.selectedOptions[0].text.trim()).toBe('Oldest first');
  });

  it.each([
    { label: 'Newest first', sort: 'newest' },
    { label: 'Name A to Z', sort: 'nameAsc' },
    { label: 'Name Z to A', sort: 'nameDesc' },
  ])('shows the divisions in the API order for "$label"', async ({ label, sort }) => {
    // Arrange
    const u8: Division = { id: 1, seasonId: 8, name: 'U8' };
    const u10: Division = { id: 2, seasonId: 8, name: 'U10' };
    const getDivisions = vi.fn((_leagueId: number, _seasonId: number, chosen: DivisionSort) =>
      of(chosen === 'oldest' ? [u8, u10] : [u10, u8]),
    );
    const fixture = await renderPage({ getSeason: () => of(season) }, { getDivisions });
    const page: HTMLElement = fixture.nativeElement;

    // Act
    pickSort(page, label);
    await fixture.whenStable();

    // Assert
    expect(getDivisions).toHaveBeenLastCalledWith(5, 8, sort);
    expect(listedNames(page)).toEqual(['U10', 'U8']);
  });

  it('keeps the latest choice when an earlier answer arrives late', async () => {
    // Arrange
    const newestAnswer = new Subject<Division[]>();
    const nameAscAnswer = new Subject<Division[]>();
    const getDivisions = (_leagueId: number, _seasonId: number, chosen: DivisionSort) => {
      if (chosen === 'newest') return newestAnswer;
      if (chosen === 'nameAsc') return nameAscAnswer;
      return of([]);
    };
    const fixture = await renderPage({ getSeason: () => of(season) }, { getDivisions });
    const page: HTMLElement = fixture.nativeElement;

    // Act
    pickSort(page, 'Newest first');
    pickSort(page, 'Name A to Z');
    nameAscAnswer.next([{ id: 2, seasonId: 8, name: 'From name A to Z' }]);
    nameAscAnswer.complete();
    newestAnswer.next([{ id: 1, seasonId: 8, name: 'From newest first' }]);
    newestAnswer.complete();
    await fixture.whenStable();

    // Assert
    expect(listedNames(page)).toEqual(['From name A to Z']);
  });

  it('shows "No divisions yet." when the season has no divisions', async () => {
    // Act
    const fixture = await renderPage(
      { getSeason: () => of(season) },
      { getDivisions: () => of([]) },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(page.textContent).toContain('No divisions yet.');
    expect(page.querySelector('ul')).toBeNull();
  });

  it("shows the API's message and no list when the season doesn't exist", async () => {
    // Arrange
    const notFound = () =>
      throwError(
        () =>
          new HttpErrorResponse({
            status: 404,
            statusText: 'Not Found',
            error: {
              title: 'Not Found',
              status: 404,
              detail: 'Season 8 was not found in league 5.',
            },
          }),
      );

    // Act
    const fixture = await renderPage({ getSeason: notFound }, { getDivisions: notFound });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(alertText(page)).toBe('Season 8 was not found in league 5.');
    expect(page.querySelector('h1')).toBeNull();
    expect(page.querySelector('select')).toBeNull();
    expect(page.querySelector('ul')).toBeNull();
    expect(page.textContent).not.toContain('No divisions yet.');
  });

  it('shows an error message when the divisions cannot load', async () => {
    // Act
    const fixture = await renderPage(
      { getSeason: () => of(season) },
      { getDivisions: connectionFailed },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(alertText(page)).toBe('The divisions could not be loaded.');
    expect(page.querySelector('ul')).toBeNull();
    expect(page.textContent).not.toContain('No divisions yet.');
  });

  it('replaces the list with an error when a new sort fails, and recovers on the next one', async () => {
    // Arrange
    const divisions: Division[] = [{ id: 1, seasonId: 8, name: 'U8' }];
    const getDivisions = (_leagueId: number, _seasonId: number, chosen: DivisionSort) =>
      chosen === 'newest' ? connectionFailed() : of(divisions);
    const fixture = await renderPage({ getSeason: () => of(season) }, { getDivisions });
    const page: HTMLElement = fixture.nativeElement;

    // Act and assert: the new sort fails
    pickSort(page, 'Newest first');
    await fixture.whenStable();
    expect(alertText(page)).toBe('The divisions could not be loaded.');
    expect(page.querySelector('ul')).toBeNull();

    // Act and assert: the next sort works
    pickSort(page, 'Name A to Z');
    await fixture.whenStable();
    expect(alertText(page)).toBeUndefined();
    expect(listedNames(page)).toEqual(['U8']);
  });

  it("links back to the league's page, even when the season does not exist", async () => {
    // Arrange
    const notFound = () =>
      throwError(() => new HttpErrorResponse({ status: 404, statusText: 'Not Found' }));

    // Act
    const fixture = await renderPage({ getSeason: notFound }, { getDivisions: notFound });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const link = Array.from(page.querySelectorAll('a')).find(
      (anchor) => anchor.textContent?.trim() === 'All seasons',
    );
    expect(link?.getAttribute('href')).toBe('/leagues/5');
  });
});

function connectionFailed() {
  return throwError(() => new HttpErrorResponse({ status: 0, statusText: 'Unknown Error' }));
}

function alertText(page: HTMLElement): string | undefined {
  return page.querySelector('[role="alert"]')?.textContent?.trim();
}

function findSortSelect(page: HTMLElement): HTMLSelectElement {
  const label = Array.from(page.querySelectorAll('label')).find(
    (element) => element.textContent?.trim() === 'Sort by',
  );
  const select = label?.control;
  if (!(select instanceof HTMLSelectElement)) {
    throw new Error('No dropdown labeled "Sort by" was found.');
  }
  return select;
}

function pickSort(page: HTMLElement, label: string): void {
  const select = findSortSelect(page);
  const option = Array.from(select.options).find((item) => item.text.trim() === label);
  if (!option) {
    throw new Error(`No sort option "${label}" was found.`);
  }
  select.value = option.value;
  select.dispatchEvent(new Event('change'));
}

function listedNames(page: HTMLElement): (string | undefined)[] {
  return Array.from(page.querySelectorAll('li')).map((item) => item.textContent?.trim());
}
