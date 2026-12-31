import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('creates the app', () => {
    const fixture = TestBed.createComponent(App);

    expect(fixture.componentInstance).toBeTruthy();
  });

  it('shows a nav bar with the app name and a link to the leagues page', async () => {
    // Act
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    // Assert
    const page: HTMLElement = fixture.nativeElement;
    expect(page.querySelector('mat-toolbar')?.textContent).toContain('League Manager');

    const link = Array.from(page.querySelectorAll('nav a')).find(
      (item) => item.textContent?.trim() === 'Leagues',
    );
    expect(link?.getAttribute('href')).toBe('/leagues');
  });
});
