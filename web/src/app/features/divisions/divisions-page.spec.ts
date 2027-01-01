import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DivisionsPage } from './divisions-page';

describe('DivisionsPage', () => {
  let component: DivisionsPage;
  let fixture: ComponentFixture<DivisionsPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DivisionsPage],
    }).compileComponents();

    fixture = TestBed.createComponent(DivisionsPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
