import { NgClass } from '@angular/common';
import {
  Component,
  EventEmitter,
  inject,
  Input,
  OnInit,
  Output,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { JournalSearchModalComponent } from './journal-search-modal/journal-search-modal.component';
import { MatDialog } from '@angular/material/dialog';
import { JournalService } from '../../Services/journal.service';
import { NgSelectComponent } from '@ng-select/ng-select';
import { CostcenterService } from '../../Services/costcenter.service';
import {
  DateButtonsComponent,
  DateRange,
} from './date-buttons/date-buttons.component';
import { CostCenterSelectList } from '../../Interfaces/Response/CostCenterSelectList';

@Component({
  selector: 'app-date-range',
  imports: [FormsModule, NgClass, NgSelectComponent, DateButtonsComponent],
  templateUrl: './date-range.component.html',
  styleUrl: './date-range.component.css',
})
export class DateRangeComponent implements OnInit {
  @Output() dates = new EventEmitter<object>();
  @Input() showMaxLevelFilter = false;
  @Input() isYearRange = false;
  @Input() hideFromDate = false;
  @Input() journalFilter = false;
  @Input() maxLevel: number | null = null;
  @Input() showCostCenterFilter = false;
  // Start with the given dates (even empty ones) instead of the current month
  @Input() useInitialDates = false;
  @Input() initialFrom = '';
  @Input() initialTo = '';
  readonly dialog = inject(MatDialog);
  readonly journalService = inject(JournalService);
  readonly costCenterService = inject(CostcenterService);

  from: any;
  to: any;
  costCenter: number | null = null;
  costCenters: CostCenterSelectList[] = [];
  showExtraFilters = false;
  levels = [
    ['Level & Parents', 1],
    ['Level & Childs', 6],
    ['Level Only', 11],
  ].flatMap(([group, offset]) =>
    ['1st', '2nd', '3rd', '4th', '5th'].map((name, i) => ({
      id: +offset + i,
      name: `${name} Level`,
      group,
    })),
  );

  ngOnInit(): void {
    if (this.showCostCenterFilter) {
      this.costCenterService.GetAllCostCenterSelectList().subscribe({
        next: (costCenters) => (this.costCenters = costCenters),
      });
    }
    if (this.useInitialDates) {
      this.from = this.initialFrom;
      this.to = this.initialTo;
      this.EmitDatesValue();
    } else {
      this.GetDefaultDate();
    }
    this.journalService.advancedSearch$.subscribe({
      next: (result: any) => {
        this.from = result.from;
        this.to = result.to;
      },
    });
  }

  EmitDatesValue() {
    this.dates.emit({
      from: this.from,
      to: this.to,
      maxLevel: this.maxLevel ?? null,
      costCenter: this.costCenter,
    });
  }

  ToggleExtraFilters() {
    this.showExtraFilters = !this.showExtraFilters;
  }
  GetDefaultDate() {
    const year = new Date().getFullYear();
    this.SetRange(
      this.isYearRange
        ? { from: `${year - 2}-01-01`, to: `${year + 2}-12-31` }
        : DateButtonsComponent.CurrentMonth(),
    );
  }

  SetRange(range: DateRange) {
    this.from = range.from;
    this.to = range.to;
    this.EmitDatesValue();
  }

  openDialog() {
    this.dialog.open(JournalSearchModalComponent, {
      panelClass: 'journal-search-dialog',
      width: '600px',
      maxWidth: '95vw',
      maxHeight: '95vh',
      autoFocus: false,
      data: {
        from: this.from,
        to: this.to,
      },
    });
  }
}
