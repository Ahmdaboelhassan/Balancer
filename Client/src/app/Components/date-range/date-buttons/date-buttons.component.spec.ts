import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DateButtonsComponent, DateRange } from './date-buttons.component';

describe('DateButtonsComponent', () => {
  let component: DateButtonsComponent;
  let fixture: ComponentFixture<DateButtonsComponent>;
  let range: DateRange;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DateButtonsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(DateButtonsComponent);
    component = fixture.componentInstance;
    component.rangeChange.subscribe((r) => (range = r));
    fixture.detectChanges();
  });

  it('should move to the previous month from its last day', () => {
    component.from = '2025-03-31';
    component.ShiftMonth(-1);
    expect(range).toEqual({ from: '2025-02-01', to: '2025-02-28' });
  });

  it('should move over the end of the year', () => {
    component.from = '2025-12-01';
    component.ShiftMonth(1);
    expect(range).toEqual({ from: '2026-01-01', to: '2026-01-31' });
  });

  it('should start the week on Saturday', () => {
    jasmine.clock().install().mockDate(new Date(2025, 0, 1));
    component.SetCurrentWeek();
    jasmine.clock().uninstall();
    expect(range).toEqual({ from: '2024-12-28', to: '2025-01-03' });
  });
});
