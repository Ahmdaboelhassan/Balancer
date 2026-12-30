import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialogClose,
  MatDialogRef,
} from '@angular/material/dialog';
import { JournalService } from '../../../Services/journal.service';
import { Inject } from '@angular/core';
import { NgSelectComponent } from '@ng-select/ng-select';

@Component({
  selector: 'app-journal-search-modal',
  imports: [MatDialogClose, ReactiveFormsModule, NgSelectComponent],
  templateUrl: './journal-search-modal.component.html',
  styleUrl: './journal-search-modal.component.css',
})
export class JournalSearchModalComponent {
  journalForm!: FormGroup;
  // The api searches by code or amount when the key starts with the prefix
  keyTypes = [
    { id: 'name', name: 'Name', prefix: '' },
    { id: 'code', name: 'Code', prefix: 'C:' },
    { id: 'amount', name: 'Amount', prefix: 'A:' },
  ];
  orderOptions = [
    { id: '1', name: 'Created Date [ASC]' },
    { id: '2', name: 'Created Date [DESC]' },
    { id: '3', name: 'Last Update [ASC]' },
    { id: '4', name: 'Last Update [DESC]' },
    { id: '5', name: 'Amount [ASC]' },
    { id: '6', name: 'Amount [DESC]' },
    { id: '7', name: 'Code [ASC]' },
    { id: '8', name: 'Code [DESC]' },
    { id: '9', name: 'Period [ASC]' },
    { id: '10', name: 'Period [DESC]' },
  ];
  typeOptions = [
    { id: '0', name: 'All' },
    { id: '1', name: 'Add' },
    { id: '2', name: 'Subtract' },
    { id: '3', name: 'Due' },
    { id: '4', name: 'Forward' },
    { id: '5', name: 'Investment' },
  ];
  from: string;
  to: string;
  constructor(
    private fb: FormBuilder,
    private journalService: JournalService,
    private dialogRef: MatDialogRef<JournalSearchModalComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
  ) {
    this.intializeForm(data.from, data.to);
  }

  Search() {
    // getRawValue also includes the disabled fields
    this.journalService.lastAdvancedSearch = this.journalForm.getRawValue();
    this.journalService.advancedSearch$.next({
      ...this.journalForm.value,
      key: this.GetPrefixedKey(),
    });
    this.dialogRef.close();
  }

  get isNumberKey(): boolean {
    return this.journalForm.get('keyType').value !== 'name';
  }

  // An empty key is sent without a prefix, because the api ignores a prefix without a number
  private GetPrefixedKey(): string {
    const { key, keyType } = this.journalForm.getRawValue();
    const value = `${key ?? ''}`.trim();
    const prefix = this.keyTypes.find((t) => t.id === keyType)?.prefix ?? '';
    return value ? prefix + value : '';
  }

  ChangeKeyType() {
    // Text can't be used as a code or an amount
    if (this.isNumberKey && isNaN(Number(this.journalForm.get('key').value))) {
      this.journalForm.patchValue({ key: '' });
    }
  }

  // True when any option differs from the defaults (dates are always filled, so they don't count)
  get hasValue(): boolean {
    const form = this.journalForm.getRawValue();
    return (
      !!form.key ||
      form.keyType !== 'name' ||
      form.filterByKey ||
      !form.filterByDate ||
      form.orderBy !== '2' ||
      form.type !== '0'
    );
  }

  Clear() {
    const { from, to } = this.journalForm.getRawValue();
    this.journalService.lastAdvancedSearch = null;
    this.intializeForm(this.data.from || from, this.data.to || to);
  }

  intializeForm(from, to) {
    const last = this.journalService.lastAdvancedSearch;
    const filterByDate = last?.filterByDate ?? true;
    const filterByKey = last?.filterByKey ?? false;

    this.journalForm = this.fb.group({
      key: [{ value: last?.key ?? '', disabled: !filterByKey }],
      keyType: [{ value: last?.keyType ?? 'name', disabled: !filterByKey }],
      filterByDate: [filterByDate],
      filterByKey: [filterByKey],
      // The page dates come first; they are empty after a search without dates
      from: [{ value: from || last?.from, disabled: !filterByDate }],
      to: [{ value: to || last?.to, disabled: !filterByDate }],
      orderBy: [last?.orderBy ?? '2'],
      type: [last?.type ?? '0'],
    });
  }

  ChangeFilterByDate() {
    if (this.journalForm.get('filterByDate').value) {
      this.journalForm.get('from')?.enable();
      this.journalForm.get('to')?.enable();
    } else {
      this.journalForm.get('from')?.disable();
      this.journalForm.get('to')?.disable();
    }
  }

  ChangeFilterByKey() {
    if (this.journalForm.get('filterByKey').value) {
      this.journalForm.get('key')?.enable();
      this.journalForm.get('keyType')?.enable();
      this.journalForm.get('from')?.disable();
      this.journalForm.get('to')?.disable();
      this.journalForm.patchValue({ filterByDate: false });
    } else {
      this.journalForm.get('key')?.disable();
      this.journalForm.get('keyType')?.disable();
    }
  }
  // Quick dates, same ranges as the date range buttons
  SetToday() {
    const today = new Date();
    this.SetDates(today, today);
  }

  // The week starts on Saturday
  SetCurrentWeek() {
    const today = new Date();
    const start = today.getDate() - ((today.getDay() + 1) % 7);
    this.SetDates(
      new Date(today.getFullYear(), today.getMonth(), start),
      new Date(today.getFullYear(), today.getMonth(), start + 6),
    );
  }

  SetCurrentMonth() {
    const today = new Date();
    this.SetMonth(today.getFullYear(), today.getMonth());
  }

  ShiftMonth(offset: number) {
    const from: string = this.journalForm.get('from').value;
    const date = from ? new Date(`${from}T00:00:00`) : new Date();
    this.SetMonth(date.getFullYear(), date.getMonth() + offset);
  }

  private SetMonth(year: number, month: number) {
    this.SetDates(new Date(year, month, 1), new Date(year, month + 1, 0));
  }

  private SetDates(from: Date, to: Date) {
    const format = (d: Date) =>
      [
        d.getFullYear(),
        `${d.getMonth() + 1}`.padStart(2, '0'),
        `${d.getDate()}`.padStart(2, '0'),
      ].join('-');
    this.journalForm.patchValue({ from: format(from), to: format(to) });
  }

  GetJournalsSummery() {
    this.journalService.journalsSummary$.next(true);
    this.dialogRef.close();
  }
}
