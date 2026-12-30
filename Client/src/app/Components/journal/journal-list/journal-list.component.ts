import { Component, Input, OnInit } from '@angular/core';
import { NgClass } from '@angular/common';
import { MatMenuModule } from '@angular/material/menu';
import { JournalListItemComponent } from './journal-list-item/journal-list-item.component';
import { JournalListItem } from '../../../Interfaces/Response/JournalListItem';

@Component({
  selector: 'app-journal-list',
  imports: [JournalListItemComponent, NgClass, MatMenuModule],
  templateUrl: './journal-list.component.html',
  styleUrl: './journal-list.component.css',
})
export class JournalListComponent implements OnInit {
  @Input() journals: JournalListItem[] | any;
  // Each page has its own saved view
  @Input({ required: true }) page: string;

  readonly columnOptions = [1, 2, 3, 4];
  // Full class names, because tailwind can't find names built at runtime
  readonly gridClasses: Record<number, string> = {
    1: 'grid-cols-1',
    2: 'grid-cols-1 md:grid-cols-2',
    3: 'grid-cols-1 md:grid-cols-2 lg:grid-cols-3',
    4: 'grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4',
  };

  columns = 1;

  ngOnInit(): void {
    this.columns = this.GetSavedColumns()[this.page] ?? 1;
  }

  SetColumns(columns: number) {
    this.columns = columns;
    localStorage.setItem(
      'journalListColumns',
      JSON.stringify({ ...this.GetSavedColumns(), [this.page]: columns }),
    );
  }

  // One object for all pages, like { journals: 3, periodJournals: 2 }
  private GetSavedColumns(): Record<string, number> {
    return JSON.parse(localStorage.getItem('journalListColumns')) ?? {};
  }
}
