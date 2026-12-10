import { Component } from '@angular/core';
import { DateRangeComponent } from '../date-range/date-range.component';
import { ReportService } from '../../Services/report.service';
import { Title } from '@angular/platform-browser';
import {
  BudgetSummaryDTO,
  BudgetSummaryReportDTO,
} from '../../Interfaces/Response/BudgetSummaryReportDTO';
import { CurrencyPipe, DecimalPipe, NgClass } from '@angular/common';
import { RouterLink } from '@angular/router';
import Swal from 'sweetalert2';
import {
  BudgetAccountTypeOptions,
  BudgetAccountTypes,
} from '../../Enums/BudgetAccountTypes';

@Component({
  selector: 'app-budget-summary',
  imports: [DateRangeComponent, CurrencyPipe, DecimalPipe, RouterLink, NgClass],
  templateUrl: './budget-summary.component.html',
  styleUrl: './budget-summary.component.css',
})
export class BudgetSummaryComponent {
  periods: BudgetSummaryDTO[] = [];
  // Each grid lists its accounts followed by its total row
  accountGrids: { title: string; accounts: BudgetSummaryDTO[] }[] = [
    { title: 'Pay Once', accounts: [] },
    { title: 'Incremental', accounts: [] },
    { title: 'Out Side Budget', accounts: [] },
  ];
  savings: BudgetSummaryDTO[] = [];
  to: string;
  from: string;

  constructor(
    private reportService: ReportService,
    private titleService: Title,
  ) {
    this.titleService.setTitle('Budget Summary');
  }

  getTypeLabel(type: BudgetAccountTypes): string {
    return BudgetAccountTypeOptions.find((o) => o.value === type)?.label ?? '';
  }

  // Budget account notes are plain text; the saving target note is rich text (html)
  showNote(account: BudgetSummaryDTO, isHtml = false) {
    Swal.fire({
      title: account.name,
      ...(isHtml
        ? { html: `<div style="text-align:start">${account.notes ?? ''}</div>` }
        : { text: account.notes ?? '' }),
      icon: 'info',
      confirmButtonText: 'Close',
    });
  }

  GetBudgetSummary(dates: any) {
    this.to = dates.to;
    this.from = dates.from;

    this.reportService.GetBudgetSummary(dates.from, dates.to).subscribe({
      next: (result) => {
        this.periods = result.periods ?? [];
        this.accountGrids = [
          { title: 'Pay Once', accounts: result.payOnceAccounts ?? [] },
          { title: 'Incremental', accounts: result.incrementalAccounts ?? [] },
          { title: 'Month Plan', accounts: result.monthPlanAccounts ?? [] },
          {
            title: 'Out Side Budget',
            accounts: result.outSideBudgetAccounts ?? [],
          },
        ];
        this.savings = result.savings ?? [];
      },
    });
  }
}
