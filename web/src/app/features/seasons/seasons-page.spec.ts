import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { Season } from './season';
import { SeasonApi } from './season-api';
import { SeasonsPage } from './seasons-page';
import { LeagueApi } from '../leagues/league-api';
import { HttpErrorResponse } from '@angular/common/http';
import { provideRouter } from '@angular/router';

describe('SeasonsPage', () => {
  async function renderPage(fakeLeagueApi: Partial<LeagueApi>, fakeSeasonApi: Partial<SeasonApi>) {
    TestBed.configureTestingModule({
      imports: [SeasonsPage],
      providers: [
        provideRouter([]),
        { provide: LeagueApi, useValue: fakeLeagueApi },
        { provide: SeasonApi, useValue: fakeSeasonApi },
      ],
    });

    const fixture = TestBed.createComponent(SeasonsPage);
    fixture.componentRef.setInput('leagueId', '5');
    await fixture.whenStable();
    return fixture;
  }

  it('shows the league name as the heading', async () => {
    // Arrange
    const getLeague = vi.fn().mockReturnValue(of({ id: 5, name: 'Cedar League' }));

    // Act
    const fixture = await renderPage({ getLeague }, { getSeasons: () => of([]) });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(page.querySelector('h1')?.textContent?.trim()).toBe('Cedar League');
    expect(getLeague).toHaveBeenCalledWith(5);
  });

  it('lists each season with its dates in the order the API returns them', async () => {
    // Arrange
    const seasons: Season[] = [
      { id: 2, leagueId: 5, name: 'Spring 2028', startDate: '2028-03-01', endDate: '2028-06-01' },
      { id: 1, leagueId: 5, name: 'Fall 2027', startDate: '2027-09-01', endDate: '2027-11-15' },
    ];
    const getSeasons = vi.fn().mockReturnValue(of(seasons));

    // Act
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const items = Array.from(page.querySelectorAll('li')).map((item) =>
      item.textContent?.replace(/\s+/g, ' ').trim(),
    );
    expect(items).toEqual([
      'Spring 2028: Mar 1, 2028 to Jun 1, 2028',
      'Fall 2027: Sep 1, 2027 to Nov 15, 2027',
    ]);
    expect(getSeasons).toHaveBeenCalledWith(5);
  });

  it('links each season name to its divisions page', async () => {
    // Arrange
    const seasons: Season[] = [
      { id: 9, leagueId: 5, name: 'Spring 2028', startDate: '2028-03-01', endDate: '2028-06-01' },
      { id: 4, leagueId: 5, name: 'Fall 2027', startDate: '2027-09-01', endDate: '2027-11-15' },
    ];

    // Act
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons: () => of(seasons) },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const links = Array.from(page.querySelectorAll<HTMLAnchorElement>('li a'));
    expect(links.map((link) => link.textContent?.trim())).toEqual(['Spring 2028', 'Fall 2027']);
    expect(links.map((link) => link.getAttribute('href'))).toEqual([
      '/leagues/5/seasons/9',
      '/leagues/5/seasons/4',
    ]);
  });

  it('shows "No seasons yet." when the league has no seasons', async () => {
    // Act
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons: () => of([]) },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(page.textContent).toContain('No seasons yet.');
    expect(page.querySelector('ul')).toBeNull();
  });

  it("shows the API's message and no list when the league doesn't exist", async () => {
    // Arrange
    const notFound = () =>
      throwError(
        () =>
          new HttpErrorResponse({
            status: 404,
            statusText: 'Not Found',
            error: { title: 'Not Found', status: 404, detail: 'League 5 was not found.' },
          }),
      );

    // Act
    const fixture = await renderPage({ getLeague: notFound }, { getSeasons: notFound });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const alert = page.querySelector('[role="alert"]');
    expect(alert?.textContent?.trim()).toBe('League 5 was not found.');
    expect(page.querySelector('h1')).toBeNull();
    expect(page.querySelector('ul')).toBeNull();
    expect(page.textContent).not.toContain('No seasons yet.');
    expect(page.querySelector('form')).toBeNull();
  });

  it('shows an error message when the seasons cannot load', async () => {
    // Arrange
    const getSeasons = () =>
      throwError(() => new HttpErrorResponse({ status: 0, statusText: 'Unknown Error' }));

    // Act
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const alert = page.querySelector('[role="alert"]');
    expect(alert?.textContent?.trim()).toBe('The seasons could not be loaded.');
    expect(page.querySelector('ul')).toBeNull();
    expect(page.textContent).not.toContain('No seasons yet.');
    expect(page.querySelector('form')).toBeNull();
  });

  it('links back to the leagues page, even when the league does not exist', async () => {
    // Arrange
    const notFound = () =>
      throwError(() => new HttpErrorResponse({ status: 404, statusText: 'Not Found' }));

    // Act
    const fixture = await renderPage({ getLeague: notFound }, { getSeasons: notFound });

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    const link = Array.from(page.querySelectorAll('a')).find(
      (anchor) => anchor.textContent?.trim() === 'All leagues',
    );
    expect(link?.getAttribute('href')).toBe('/leagues');
  });

  it('shows a form with a name, a start date, an end date, and a Create button', async () => {
    // Act
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons: () => of([]) },
    );

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(findField(page, 'Season name').type).toBe('text');
    expect(findField(page, 'Start date').type).toBe('date');
    expect(findField(page, 'End date').type).toBe('date');
    expect(findButton(page, 'Create').type).toBe('submit');
  });

  it('shows the message from the API and keeps the form when the name is already taken', async () => {
    // Arrange
    const detail = 'A season named "Spring 2027" already exists in league 5.';
    const createSeason = vi.fn().mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 409,
            statusText: 'Conflict',
            error: { title: 'Conflict', status: 409, detail },
          }),
      ),
    );
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons: () => of([]), createSeason },
    );
    const page: HTMLElement = fixture.nativeElement;

    // Act
    typeInto(findField(page, 'Season name'), 'Spring 2027');
    typeInto(findField(page, 'Start date'), '2027-03-01');
    typeInto(findField(page, 'End date'), '2027-06-01');
    findButton(page, 'Create').click();
    await fixture.whenStable();

    // Assert
    const alert = page.querySelector('[role="alert"]');
    expect(alert?.textContent?.trim()).toBe(detail);
    expect(findField(page, 'Season name').value).toBe('Spring 2027');
    expect(findField(page, 'Start date').value).toBe('2027-03-01');
    expect(findField(page, 'End date').value).toBe('2027-06-01');
  });

  it('creates a season, shows it in the list, and clears the form', async () => {
    // Arrange
    const createdSeason: Season = {
      id: 12,
      leagueId: 5,
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    };
    const getSeasons = vi
      .fn()
      .mockReturnValueOnce(of([]))
      .mockReturnValueOnce(of([createdSeason]));
    const createSeason = vi.fn().mockReturnValue(of(createdSeason));
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons, createSeason },
    );
    const page: HTMLElement = fixture.nativeElement;

    let reloadPrevented = false;
    page.querySelector('form')?.addEventListener('submit', (event) => {
      reloadPrevented = event.defaultPrevented;
    });

    // Act
    typeInto(findField(page, 'Season name'), 'Spring 2027');
    typeInto(findField(page, 'Start date'), '2027-03-01');
    typeInto(findField(page, 'End date'), '2027-06-01');
    findButton(page, 'Create').click();
    await fixture.whenStable();

    // Assert
    expect(createSeason).toHaveBeenCalledWith(5, {
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
    });
    expect(reloadPrevented).toBe(true);

    const items = Array.from(page.querySelectorAll('li')).map((item) =>
      item.textContent?.replace(/\s+/g, ' ').trim(),
    );
    expect(items).toEqual(['Spring 2027: Mar 1, 2027 to Jun 1, 2027']);

    expect(findField(page, 'Season name').value).toBe('');
    expect(findField(page, 'Start date').value).toBe('');
    expect(findField(page, 'End date').value).toBe('');
    expect(page.querySelector('mat-error')).toBeNull();
  });

  it.each([
    {
      problem: 'an empty name',
      name: '',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
      message: 'Season name is required.',
    },
    {
      problem: 'a name with only spaces',
      name: '   ',
      startDate: '2027-03-01',
      endDate: '2027-06-01',
      message: 'Season name is required.',
    },
    {
      problem: 'a name over 100 characters',
      name: 'a'.repeat(101),
      startDate: '2027-03-01',
      endDate: '2027-06-01',
      message: 'Season name must be 100 characters or fewer.',
    },
    {
      problem: 'a missing start date',
      name: 'Spring 2027',
      startDate: '',
      endDate: '2027-06-01',
      message: 'Start date is required.',
    },
    {
      problem: 'a missing end date',
      name: 'Spring 2027',
      startDate: '2027-03-01',
      endDate: '',
      message: 'End date is required.',
    },
  ])(
    'shows an error and sends no request for $problem',
    async ({ name, startDate, endDate, message }) => {
      // Arrange
      const createSeason = vi.fn();
      const fixture = await renderPage(
        { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
        { getSeasons: () => of([]), createSeason },
      );
      const page: HTMLElement = fixture.nativeElement;

      // Act
      typeInto(findField(page, 'Season name'), name);
      typeInto(findField(page, 'Start date'), startDate);
      typeInto(findField(page, 'End date'), endDate);
      findButton(page, 'Create').click();
      await fixture.whenStable();

      // Assert
      const messages = Array.from(page.querySelectorAll('mat-error')).map((error) =>
        error.textContent?.trim(),
      );
      expect(messages).toEqual([message]);
      expect(createSeason).not.toHaveBeenCalled();
    },
  );

  it.each([
    { problem: 'the same day as the start date', endDate: '2027-03-01' },
    { problem: 'before the start date', endDate: '2027-02-28' },
  ])('shows an error and sends no request when the end date is $problem', async ({ endDate }) => {
    // Arrange
    const createSeason = vi.fn().mockReturnValue(of({}));
    const fixture = await renderPage(
      { getLeague: () => of({ id: 5, name: 'Cedar League' }) },
      { getSeasons: () => of([]), createSeason },
    );
    const page: HTMLElement = fixture.nativeElement;

    // Act
    typeInto(findField(page, 'Season name'), 'Spring 2027');
    typeInto(findField(page, 'Start date'), '2027-03-01');
    typeInto(findField(page, 'End date'), endDate);
    findButton(page, 'Create').click();
    await fixture.whenStable();

    // Assert
    expect(createSeason).not.toHaveBeenCalled();
    const messages = Array.from(page.querySelectorAll('mat-error')).map((error) =>
      error.textContent?.trim(),
    );
    expect(messages).toEqual(['End date must be after the start date.']);
  });

  function findField(page: HTMLElement, labelText: string): HTMLInputElement {
    const label = Array.from(page.querySelectorAll('label')).find(
      (candidate) => candidate.textContent?.trim() === labelText,
    );
    if (!label) {
      throw new Error(`The "${labelText}" label was not found.`);
    }

    const field = page.querySelector<HTMLInputElement>(`#${label.htmlFor}`);
    if (!field) {
      throw new Error(`The "${labelText}" field was not found.`);
    }

    return field;
  }

  function typeInto(field: HTMLInputElement, value: string): void {
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  function findButton(page: HTMLElement, text: string): HTMLButtonElement {
    const button = Array.from(page.querySelectorAll('button')).find(
      (candidate) => candidate.textContent?.trim() === text,
    );
    if (!button) {
      throw new Error(`The "${text}" button was not found.`);
    }

    return button;
  }
});
