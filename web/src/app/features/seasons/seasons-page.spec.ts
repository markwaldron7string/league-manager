import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SeasonsPage } from './seasons-page';

describe('SeasonsPage', () => {
  let component: SeasonsPage;
  let fixture: ComponentFixture<SeasonsPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SeasonsPage],
    }).compileComponents();

    fixture = TestBed.createComponent(SeasonsPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
