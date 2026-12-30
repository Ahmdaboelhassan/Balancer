import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Title } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import { DateRangeComponent } from '../date-range/date-range.component';
import { JournalListComponent } from './journal-list/journal-list.component';
import { JournalListItem } from '../../Interfaces/Response/JournalListItem';
import { JournalService } from '../../Services/journal.service';
import Swal from 'sweetalert2';
import { CurrencyPipe } from '@angular/common';
import Chart from 'chart.js/auto';

@Component({
  selector: 'app-journal',
  imports: [DateRangeComponent, JournalListComponent, DateRangeComponent],
  templateUrl: './journal.component.html',
  styleUrl: './journal.component.css',
  providers: [CurrencyPipe],
})
export class JournalComponent implements OnInit {
  journals: JournalListItem[] = [];
  initialFrom = '';
  initialTo = '';
  private destroyRef = inject(DestroyRef);
  // Same colors as the home pie chart, same order as the summary table
  private readonly journalTypes = [
    { id: 1, name: 'Add', color: 'rgba(34, 197, 94, 0.8)' },
    { id: 2, name: 'Subtract', color: 'rgba(239, 68, 68, 0.8)' },
    { id: 4, name: 'Forward', color: 'rgba(234, 179, 8, 0.8)' },
    { id: 5, name: 'Investment', color: 'rgba(168, 85, 247, 0.8)' },
    { id: 3, name: 'Due', color: 'rgba(59, 130, 246, 0.8)' },
  ];

  constructor(
    private titleService: Title,
    private journalService: JournalService,
    private currency: CurrencyPipe,
    private route: ActivatedRoute,
    private router: Router,
  ) {
    this.titleService.setTitle('Journals');
  }
  ngOnInit(): void {
    // Dates in the url restore the same list when coming back to this page
    this.initialFrom = this.route.snapshot.queryParams['from'] || '';
    this.initialTo = this.route.snapshot.queryParams['to'] || '';

    this.journalService.advancedSearch$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
      next: (keys) => {
        this.AdvancedSearchJournals(keys);
      },
    });

    this.journalService.journalsSummary$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
      next: () => {
        const grouped = this.journals.reduce((acc, item) => {
          const t = item.type;

          if (!acc[t]) {
            acc[t] = {
              count: 0,
              totalAmount: 0,
            };
          }

          acc[t].count++;
          acc[t].totalAmount += item.amount;

          return acc;
        }, {});

        const addAmount = this.currency.transform(
          grouped[1]?.totalAmount || 0,
          'USD',
          'symbol',
          '1.2-2',
        );
        const subtractAmount = this.currency.transform(
          grouped[2]?.totalAmount * -1 || 0,
          'USD',
          'symbol',
          '1.2-2',
        );
        const dueAmount = this.currency.transform(
          grouped[3]?.totalAmount || 0,
          'USD',
          'symbol',
          '1.2-2',
        );
        const forwardAmount = this.currency.transform(
          grouped[4]?.totalAmount || 0,
          'USD',
          'symbol',
          '1.2-2',
        );
        const investmentAmount = this.currency.transform(
          grouped[5]?.totalAmount || 0,
          'USD',
          'symbol',
          '1.2-2',
        );
        // Subtract amounts are stored as negative, so adding them gives add - subtract
        const revenue =
          (grouped[1]?.totalAmount || 0) + (grouped[2]?.totalAmount || 0);
        const revenueAmount = this.currency.transform(
          revenue,
          'USD',
          'symbol',
          '1.2-2',
        );
        let charts: Chart[] = [];
        Swal.fire({
          title: 'Journals Summery',
          width: '800px',
          html: `
            ${
              this.journals.length
                ? `
                  <div class="grid grid-cols-1 lg:grid-cols-2 gap-3 mb-4">
                    <div class="border border-gray-300 rounded-lg p-3">
                      <div class="relative h-60"><canvas id="journalsPieChart"></canvas></div>
                    </div>
                    <div class="border border-gray-300 rounded-lg p-3">
                      <div class="relative h-60"><canvas id="journalsBarChart"></canvas></div>
                    </div>
                  </div>
            `
                : ''
            }
            <div class="overflow-x-auto">
              <table class="min-w-full border border-gray-300 rounded-lg text-sm lg:text-lg">
                <thead class="bg-gray-100 border-b text-center">
                  <tr>
                    <th class="px-4 py-2 text-left font-semibold border-r">Journal Type</th>
                    <th class="px-4 py-2 text-left font-semibold border-r">Count</th>
                    <th class="px-4 py-2 text-left font-semibold">Total Amount</th>
                  </tr>
                </thead>

                <tbody>
                  <tr class="border-b text-end">
                    <td class="py-2 px-4 border-r font-semibold text-start bg-gray-100 border-b">Add</td>
                    <td class="px-4 py-2 border-r text-green-500">${
                      grouped[1]?.count || 0
                    }</td>
                    <td class="px-4 py-2 text-green-500">${addAmount}</td>
                  </tr>
                  <tr class="border-b bg-gray-50 text-end">
                    <td class="px-4 py-2 border-r font-semibold text-start bg-gray-100 border-b">Subtract</td>
                    <td class="px-4 py-2 border-r text-red-500">${
                      grouped[2]?.count || 0
                    }</td>
                    <td class="px-4 py-2 text-red-500">${subtractAmount}</td>
                  </tr>
                  <tr class="border-b text-end">
                    <td class="px-4 py-2 border-r font-semibold text-start bg-gray-100 border-b">Forward</td>
                    <td class="px-4 py-2 border-r text-orange-500">${
                      grouped[4]?.count || 0
                    }</td>
                    <td class="px-4 py-2 text-orange-500">${forwardAmount}</td>
                  </tr>
                   <tr class="border-b bg-gray-50 text-end">
                    <td class="px-4 py-2 border-r font-semibold text-start bg-gray-100 border-b">Investment</td>
                    <td class="px-4 py-2 border-r text-purple-500">${
                      grouped[5]?.count || 0
                    }</td>
                    <td class="px-4 py-2 text-purple-500">${investmentAmount}</td>
                  </tr>
                  <tr class="border-b bg-gray-50 text-end">
                    <td class="px-4 py-2 border-r font-semibold text-start bg-gray-100 border-b">Due</td>
                    <td class="px-4 py-2 border-r text-blue-500">${
                      grouped[3]?.count || 0
                    }</td>
                    <td class="px-4 py-2 text-blue-500">${dueAmount}</td>
                  </tr>
                
                </tbody>
              </table>
            </div>
            <div class="mt-4 flex items-center justify-between rounded-lg border p-4 ${
              revenue < 0
                ? 'border-red-300 bg-red-50 text-red-600'
                : 'border-green-300 bg-green-50 text-green-600'
            }">
              <div class="text-start">
                <p class="font-semibold text-lg text-slate-800">Revenue</p>
                <p class="text-sm text-slate-500">Add - Subtract</p>
              </div>
              <span class="text-xl lg:text-2xl font-bold">${revenueAmount}</span>
            </div>
          `,
          showConfirmButton: false,
          showCloseButton: true,
          didOpen: (popup) => {
            charts = this.CreateSummaryCharts(popup, grouped);
          },
          didDestroy: () => charts.forEach((chart) => chart.destroy()),
        });
      },
    });
  }

  private CreateSummaryCharts(
    container: HTMLElement,
    summary: Record<number, { count: number; totalAmount: number }>,
  ): Chart[] {
    const pie = container.querySelector<HTMLCanvasElement>('#journalsPieChart');
    const bar = container.querySelector<HTMLCanvasElement>('#journalsBarChart');
    if (!pie || !bar) {
      return [];
    }

    const labels = this.journalTypes.map((t) => t.name);
    const backgroundColor = this.journalTypes.map((t) => t.color);

    return [
      new Chart(pie, {
        type: 'pie',
        data: {
          labels,
          datasets: [
            {
              label: 'Amount',
              data: this.journalTypes.map((t) =>
                Math.abs(summary[t.id]?.totalAmount ?? 0),
              ),
              backgroundColor,
              borderColor: '#fff',
              borderWidth: 2,
              hoverOffset: 4,
            },
          ],
        },
        options: {
          maintainAspectRatio: false,
          plugins: {
            title: { display: true, text: 'Total Amount' },
            legend: { position: 'bottom', labels: { boxWidth: 12 } },
          },
        },
      }),
      new Chart(bar, {
        type: 'bar',
        data: {
          labels,
          datasets: [
            {
              label: 'Count',
              data: this.journalTypes.map((t) => summary[t.id]?.count ?? 0),
              backgroundColor,
              borderRadius: 4,
            },
          ],
        },
        options: {
          maintainAspectRatio: false,
          plugins: {
            title: { display: true, text: 'Journals Count' },
            legend: { display: false },
          },
          scales: { y: { beginAtZero: true, ticks: { precision: 0 } } },
        },
      }),
    ];
  }

  GetJournals(dates: any) {
    if (!dates.from || !dates.to) {
      return;
    }

    // A normal date search replaces the advanced one
    this.journalService.lastAdvancedSearch = null;

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { from: dates.from, to: dates.to },
      queryParamsHandling: 'merge',
      replaceUrl: true,
    });

    this.journalService
      .GetJournals(dates.from, dates.to)
      .subscribe((result) => {
        this.journals = result;
      });
  }

  AdvancedSearchJournals(keys: any) {
    this.journalService.AvancedSearchJournals(keys).subscribe({
      next: (result) => {
        this.journals = result;
      },
    });
  }
}
