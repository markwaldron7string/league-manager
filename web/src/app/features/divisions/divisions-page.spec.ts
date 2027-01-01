import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

import { Season } from '../seasons/season';
import { SeasonApi } from '../seasons/season-api';
import { Division } from './division';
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
    const items = Array.from(page.querySelectorAll('li')).map((item) => item.textContent?.trim());
    expect(items).toEqual(['U8', 'U12', 'U10']);
    expect(getDivisions).toHaveBeenCalledWith(5, 8, 'oldest');
  });
});
