import { Component, OnInit, SecurityContext } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { AccountStatement } from '../../../Interfaces/Response/AccountStatement';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ReportService } from '../../../Services/report.service';
import { ToastrService } from 'ngx-toastr';
import { CurrencyPipe, NgClass, SlicePipe } from '@angular/common';
import Swal from 'sweetalert2';
import { DateRangeComponent } from '../../date-range/date-range.component';

@Component({
  selector: 'app-accountstatement-detials',
  imports: [RouterLink, NgClass, SlicePipe, CurrencyPipe, DateRangeComponent],
  templateUrl: './accountstatement-detials.component.html',
  styleUrl: './accountstatement-detials.component.css',
})
export class AccountstatementDetialsComponent implements OnInit {
  accountStatement: AccountStatement;
  from = '';
  to = '';

  constructor(
    private reportService: ReportService,
    private route: ActivatedRoute,
    private router: Router,
    private toestr: ToastrService,
    private sanitizer: DomSanitizer,
  ) {}

  ngOnInit(): void {
    // The date range component emits these dates on start, which loads the statement
    this.from = this.route.snapshot.queryParams['from'] || '';
    this.to = this.route.snapshot.queryParams['to'] || '';
  }

  // Called when the dates are changed in the date range: keeps them in the url and reloads the data
  onDatesChanged(dates: any) {
    this.from = dates.from || '';
    this.to = dates.to || '';

    if (this.from && this.to && this.from > this.to) {
      this.toestr.error('From date must be before To date');
      return;
    }

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { from: this.from || null, to: this.to || null },
      queryParamsHandling: 'merge',
      replaceUrl: true,
    });
    this.loadStatement();
  }

  private loadStatement() {
    const params = this.route.snapshot.queryParams;
    const account = params['account'];
    // costCenter can be repeated in the url to filter with many cost centers
    const costCenters = this.route.snapshot.queryParamMap.getAll('costCenter').filter((c) => c);
    const openingbalance = params['openingBalance'] === 'true';
    const matchAll = params['matchAll'] === 'true';

    if (!account && costCenters.length === 0) {
      this.toestr.error('Please Select Account Or Cost Center');
      return;
    }

    if (account) {
      this.reportService
        .GetAccountStatemnt(this.from, this.to, account, costCenters, matchAll, openingbalance)
        .subscribe({
          next: (accountStatement) =>
            (this.accountStatement = accountStatement),
        });
    } else {
      this.reportService
        .GetCostCenterStatemnt(this.from, this.to, costCenters, matchAll, openingbalance)
        .subscribe({
          next: (accountStatement) =>
            (this.accountStatement = accountStatement),
        });
    }
  }

  ShowDescription(title: string, description: string) {
    // Swal doesn't sanitize its html, unlike Angular's innerHTML
    const html = this.sanitizer.sanitize(SecurityContext.HTML, description);
    Swal.fire({
      titleText: title,
      html: `<div class="ql-snow"><div class="ql-editor !h-auto !p-0 text-base text-slate-700 break-words">${html}</div></div>`,
      showCloseButton: true,
      showConfirmButton: false,
    });
  }
}
