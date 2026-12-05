import { Component, OnInit, signal } from '@angular/core';
import { BaseChartDirective } from 'ng2-charts';
import { AccountsBalance } from '../../Interfaces/Response/AccountsBalance';
import { CurrencyPipe, DecimalPipe, NgClass, NgStyle } from '@angular/common';
import { HomeService } from '../../Services/home.service';
import { Title } from '@angular/platform-browser';
import { Home } from '../../Interfaces/Response/Home';
import { BudgetBarDirective } from '../../directive/budget-bar.directive';
import { slideUpAnimation } from '../../Animations/slideUpAnimation';
import { BudgetProgress } from '../../Interfaces/Response/BudgetProgress';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  imports: [
    BaseChartDirective,
    BudgetBarDirective,
    CurrencyPipe,
    DecimalPipe,
    NgClass,
    NgStyle,
    RouterLink,
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
  animations: [slideUpAnimation],
})
export class HomeComponent implements OnInit {
  home: Home;

  startOfMonth: string;
  endOfMonth: string;

  budgetProgresses: BudgetProgress[];
  currentCash: BudgetProgress | null = null;

  // Bar Chart
  RevenuesAndExpensesChart = signal({});
  RevenuesAndExpensesChartType = signal<string>('bar');
  switchRevenuesAndExpensesIcon = signal<string>('fa-chart-line');
  // Pie Chart
  pieChart = signal({});
  showPieChat = signal(true);
  switchPieIcon = signal<string>('fa-bars-progress');
  // Line Chart
  lineChart = signal({});
  // Balances
  balances = signal<AccountsBalance[]>([]);
  // Estimated Time
  timeLeft: { periods: number; days: number } = {
    periods: 0,
    days: 0,
  };

  colors = [
    'bg-green-500',
    'bg-blue-400',
    'bg-purple-500',
    'bg-red-500',
    'bg-yellow-500',
    'bg-orange-500',
    'bg-rose-500',
  ];
  icons = [
    'fa-solid fa-vault',
    'fa-solid fa-building-columns',
    'fa-solid fa-wallet',
    'fa-solid fa-calendar-days',
    'fa-solid fa-hourglass-start',
    'fa-solid fa-sack-dollar',
    'fa-solid fa-house',
  ];

  constructor(
    private homeService: HomeService,
    private titleService: Title,
  ) {}
  ngOnInit(): void {
    this.titleService.setTitle('Balancer');
    this.AddCurrentMonthDatesRange();
    this.homeService.GetHome().subscribe({
      next: (result) => {
        this.home = result;
        this.budgetProgresses = this.GetBudgetProgress(this.home, false);
        this.currentCash = result.budget.currentCash;
        this.balances.set(result.accountsSummary);
        this.InitializeLineChart(result.lastPeriods);
        this.IntializePieChart(result.journalsTypesSummary);
        this.IntializeRevenuesAndExpensesChart(
          result.revenues,
          result.expenses,
          result.monthsNames,
        );
        this.CalculateTimeLeft(result.periodDays);
      },
    });
  }

  IntializeRevenuesAndExpensesChart(
    revenues: number[],
    expenses: number[],
    monthsNames: string[],
  ) {
    revenues = revenues ? revenues.map((x) => (x === 0 ? null : x)) : [];
    expenses = expenses ? expenses.map((x) => (x === 0 ? null : x)) : [];

    const difference = revenues.map((el, i) =>
      el && expenses[i] ? el - expenses[i] : null,
    );

    this.RevenuesAndExpensesChart.set({
      labels: monthsNames,
      datasets: [
        {
          label: 'Revenues',
          data: revenues,
          tension: 0.2,
        },
        {
          label: 'Expenses',
          data: expenses,
          tension: 0.2,
        },
        {
          label: 'Profit',
          data: difference,
          tension: 0.2,
          hidden: true,
        },
      ],
    });
  }

  IntializePieChart(data: number[]) {
    this.pieChart.set({
      labels: ['Add', 'Subtract', 'Forward', 'Due', 'Investment'],
      datasets: [
        {
          label: 'Amount',
          data: data,
          backgroundColor: [
            'rgba(34, 197, 94, 0.8)', // Add
            'rgba(239, 68, 68, 0.8)', // Subtract
            'rgba(234, 179, 8, 0.8)', // Forward
            'rgba(59, 130, 246, 0.8)', // Due
            'rgba(168, 85, 247, 0.8)', // Investment
          ],
          borderColor: '#fff',
          borderWidth: 2,
          hoverOffset: 4,
          responsive: true,
    
        },
      ],
    });
  }
  InitializeLineChart(data: number[]) {
    this.lineChart.set({
      labels: ['', '', '', 'Current'], // x-axis labels
      datasets: [
        {
          label: 'Last Periods',
          data: data,
          fill: true,
          borderColor: 'rgb(75, 192, 192)',
          backgroundColor: 'rgba(75, 192, 192, 0.15)',
          tension: 0.5,
          pointStyle: 'circle',
          pointRadius: 5,
          pointHoverRadius: 10,
        },
      ],
    });
  }

  get IsCurrentCashShort(): boolean {
    return (this.home?.budget?.currentCash.spent ?? 0) < 0;
  }

  get EstimatedMoneyNeed(): number {
    return (this.home?.dayRate ?? 0) * this.timeLeft.days;
  }

  CalculateTimeLeft(periodDays) {
    const currentDate = new Date();

    const lastDay = new Date(
      currentDate.getFullYear(),
      currentDate.getMonth() + 1,
      1,
    );

    const timeDifference = lastDay.getTime() - currentDate.getTime();
    const days = Math.ceil(timeDifference / 1000 / 60 / 60 / 24);
    const periods = Math.floor(days / periodDays);

    this.timeLeft = { periods: periods, days: days };
  }

  ToggleBalance($event) {
    const el = $event.currentTarget as HTMLElement;
    const cover = el.querySelector('.cover');
    if (cover) {
      cover.classList.toggle('opacity-0');
    }
  }

  SwitchRevenueAndExpensesChartType() {
    this.RevenuesAndExpensesChartType.update((x) =>
      x == 'bar' ? 'line' : 'bar',
    );
    this.switchRevenuesAndExpensesIcon.update((x) =>
      x == 'fa-chart-line' ? 'fa-chart-column' : 'fa-chart-line',
    );
  }

  TogglePieChart() {
    this.showPieChat.update((x) => !x);
    this.switchPieIcon.update((x) =>
      x === 'fa-bars-progress' ? 'fa-chart-pie' : 'fa-bars-progress',
    );

    if (this.showPieChat()) {
      this.budgetProgresses = this.GetBudgetProgress(this.home, false);
    } else {
      setTimeout(() => {
        this.budgetProgresses = this.GetBudgetProgress(this.home, true);
      }, 50);
    }
  }

  GetBudgetProgress(home: Home, fillAmount: boolean): BudgetProgress[] {
    return (home.budget?.budgetProgress ?? []).map((el) => ({
      budget: el.budget,
      color: el.color,
      displayName: el.displayName,
      spent: fillAmount ? el.spent : 0,
      percentage: fillAmount ? el.percentage : 0,
    }));
  }

  scrollHorizontally(container: HTMLElement, event: WheelEvent) {
    if (event.deltaY !== 0) {
      event.preventDefault();
      container.scrollBy({
        left: event.deltaY,
        behavior: 'smooth',
      });
    }
  }

  AddCurrentMonthDatesRange() {
    const today = new Date();
    const start = new Date(today.getFullYear(), today.getMonth(), 2);
    const end = new Date(today.getFullYear(), today.getMonth() + 1, 1);

    this.startOfMonth = this.formatDate(start);
    this.endOfMonth = this.formatDate(end);
  }

  formatDate(date: Date) {
    return date.toISOString().split('T')[0];
  }
}
