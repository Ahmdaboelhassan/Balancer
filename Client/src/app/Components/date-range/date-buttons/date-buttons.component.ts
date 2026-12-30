import { Component, EventEmitter, Input, Output } from '@angular/core';

export interface DateRange {
  from: string;
  to: string;
}

@Component({
  selector: 'app-date-buttons',
  templateUrl: './date-buttons.component.html',
  styleUrl: './date-buttons.component.css',
  host: { class: 'flex', role: 'group', 'aria-label': 'Quick dates' },
})
export class DateButtonsComponent {
  // The previous and next month buttons move from this date
  @Input() from = '';
  @Input() disabled = false;
  @Input() showYear = false;
  @Output() rangeChange = new EventEmitter<DateRange>();

  // Static, so the pages can also use it for their default dates
  static CurrentMonth(): DateRange {
    const today = new Date();
    return this.GetRange(
      new Date(today.getFullYear(), today.getMonth(), 1),
      new Date(today.getFullYear(), today.getMonth() + 1, 0),
    );
  }

  SetToday() {
    const today = new Date();
    this.EmitRange(today, today);
  }

  // The week starts on Saturday
  SetCurrentWeek() {
    const today = new Date();
    const start = today.getDate() - ((today.getDay() + 1) % 7);
    this.EmitRange(
      new Date(today.getFullYear(), today.getMonth(), start),
      new Date(today.getFullYear(), today.getMonth(), start + 6),
    );
  }

  SetCurrentMonth() {
    this.rangeChange.emit(DateButtonsComponent.CurrentMonth());
  }

  SetCurrentYear() {
    const year = new Date().getFullYear();
    this.EmitRange(new Date(year, 0, 1), new Date(year, 11, 31));
  }

  ShiftMonth(offset: number) {
    const date = this.from
      ? new Date(`${this.from.slice(0, 10)}T00:00:00`)
      : new Date();
    const month = date.getMonth() + offset;
    this.EmitRange(
      new Date(date.getFullYear(), month, 1),
      new Date(date.getFullYear(), month + 1, 0),
    );
  }

  private EmitRange(from: Date, to: Date) {
    this.rangeChange.emit(DateButtonsComponent.GetRange(from, to));
  }

  // yyyy-MM-dd in local time (toISOString converts to UTC and can shift the day)
  private static GetRange(from: Date, to: Date): DateRange {
    const format = (d: Date) =>
      [
        d.getFullYear(),
        `${d.getMonth() + 1}`.padStart(2, '0'),
        `${d.getDate()}`.padStart(2, '0'),
      ].join('-');
    return { from: format(from), to: format(to) };
  }
}
