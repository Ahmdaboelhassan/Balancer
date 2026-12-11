import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { AccountStatement } from '../Interfaces/Response/AccountStatement';

import { AccountSummary } from '../Interfaces/Response/AccountSummary';
import { AccountComparer } from '../Interfaces/Response/AccountComparer';
import {
  BudgetSummaryDTO,
  BudgetSummaryReportDTO,
} from '../Interfaces/Response/BudgetSummaryReportDTO';

@Injectable({
  providedIn: 'root',
})
export class ReportService {
  url = environment.baseUrl + 'Report';

  constructor(private http: HttpClient) {}

  GetAccountStatemnt(
    from: string,
    to: string,
    account: number | string,
    costCenters: (number | string)[],
    matchAllCostCenters: boolean,
    openingBalance: boolean,
  ) {
    return this.http.post<AccountStatement>(this.url + '/AccountStatement', {
      from: from || null,
      to: to || null,
      account: Number(account),
      costCenters: (costCenters ?? []).map(Number),
      matchAllCostCenters,
      openingBalance: openingBalance,
    });
  }

  GetCostCenterStatemnt(
    from: string,
    to: string,
    costCenters: (number | string)[],
    matchAllCostCenters: boolean,
    openingBalance: boolean,
  ) {
    return this.http.post<AccountStatement>(this.url + '/CostCenterStatement', {
      from: from || null,
      to: to || null,
      costCenters: (costCenters ?? []).map(Number),
      matchAllCostCenters,
      openingBalance: openingBalance,
    });
  }

  GetAccountComparer(from, to, account, costcenter, groupType, openingBalance) {
    let url =
      this.url +
      `/AccountComparer?from=${from}&to=${to}&account=${account}&groupType=${groupType}&openingBalance=${openingBalance}`;

    if (costcenter) {
      url += `&costcenter=${costcenter}`;
    }
    return this.http.get<AccountComparer>(url);
  }

  GetIncomeStatement(from, to, costcenter) {
    let url = this.url + `/IncomeStatement?from=${from}&to=${to}`;

    if (costcenter) {
      url += `&costcenter=${costcenter}`;
    }

    return this.http.get<AccountSummary[]>(url);
  }
  GetAccountsSummary(from, to, costcenter) {
    let url = this.url + `/AccountsSummary?from=${from}&to=${to}`;

    if (costcenter) {
      url += `&costcenter=${costcenter}`;
    }

    return this.http.get<AccountSummary[]>(url);
  }

  GetBudgetSummary(from, to) {
    let url = this.url + `/BudgetSummary?from=${from}&to=${to}`;

    return this.http.get<BudgetSummaryReportDTO>(url);
  }

  GetBalanceSheet(to, maxLevel) {
    let url = this.url + `/BalanceSheet?&to=${to}`;

    if (maxLevel) {
      url += `&maxLevel=${maxLevel}`;
    }
    return this.http.get<AccountSummary[]>(url);
  }
  GetAccountsOverview(from, to, maxLevel, costcenter) {
    let url = this.url + `/AccountsOverview?from=${from}&to=${to}`;

    if (maxLevel) {
      url += `&maxLevel=${maxLevel}`;
    }
    if (costcenter) {
      url += `&costcenter=${costcenter}`;
    }
    return this.http.get<AccountSummary[]>(url);
  }
}
