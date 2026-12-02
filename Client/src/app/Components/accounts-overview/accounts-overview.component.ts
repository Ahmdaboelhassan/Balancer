import { Component } from '@angular/core';
import { DateRangeComponent } from '../date-range/date-range.component';
import { CurrencyPipe } from '@angular/common';
import { ReportService } from '../../Services/report.service';
import { Title } from '@angular/platform-browser';
import { AccountSummary } from '../../Interfaces/Response/AccountSummary';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-accounts-overview',
  imports: [CurrencyPipe, DateRangeComponent, RouterLink],
  templateUrl: './accounts-overview.component.html',
  styleUrl: './accounts-overview.component.css',
})
export class AccountsOverviewComponent {
  accounts: AccountSummary[] = [];
  to;
  from;
  costCenter;
  // Dates passed in the url (e.g. from the evaluation page)
  initialFrom = '';
  initialTo = '';

  constructor(
    private reportService: ReportService,
    private titleServive: Title,
    private route: ActivatedRoute,
  ) {
    this.titleServive.setTitle('Accounts Overview');
    const params = this.route.snapshot.queryParams;
    this.initialFrom = params['from'] || '';
    this.initialTo = params['to'] || '';
  }

  GetAccountsOverview(filter: any) {
    this.to = filter.to;
    this.from = filter.from;
    this.costCenter = filter.costCenter || null;

    this.reportService
      .GetAccountsOverview(filter.from, filter.to, filter.maxLevel, this.costCenter)
      .subscribe({
        next: (accounts) => (this.accounts = accounts),
      });
  }
}
