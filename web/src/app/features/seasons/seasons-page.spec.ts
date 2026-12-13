import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { SeasonApi } from './season-api';
import { LeagueApi } from '../leagues/league-api';
import { SeasonsPage } from './seasons-page';

describe('SeasonsPage', () => {
  async function renderPage(fakeLeagueApi: Partial<LeagueApi>, fakeSeasonApi: Partial<SeasonApi>) {
    TestBed.configureTestingModule({
      imports: [SeasonsPage],
      providers: [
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
});
