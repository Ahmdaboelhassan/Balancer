import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideRouter } from '@angular/router';

import Swal from 'sweetalert2';
import { JournalListComponent } from './journal-list.component';

describe('JournalListComponent', () => {
  let component: JournalListComponent;
  let fixture: ComponentFixture<JournalListComponent>;

  function create(page = 'journals') {
    fixture = TestBed.createComponent(JournalListComponent);
    component = fixture.componentInstance;
    component.page = page;
    component.journals = [
      { id: 1, type: 1, description: '<p>Rent <strong>May</strong><img src="x" onerror="1"></p>' },
      { id: 2, type: 2, description: '' },
      { id: 3, type: 2, description: null },
    ];
    fixture.detectChanges();
  }

  beforeEach(async () => {
    localStorage.removeItem('journalListColumns');
    await TestBed.configureTestingModule({
      imports: [JournalListComponent],
      providers: [provideRouter([]), provideNoopAnimations()],
    }).compileComponents();
    create();
  });

  afterEach(() => Swal.close());

  it('should start with one column and hidden descriptions', () => {
    expect(component.columns).toBe(1);
    expect(fixture.nativeElement.querySelector('.ql-editor')).toBeNull();
  });

  it('should show the button only on cards with a description', () => {
    const cards = fixture.nativeElement.querySelectorAll(
      'app-journal-list-item',
    );
    const buttons = [...cards].map((c) => c.querySelectorAll('button').length);
    expect(buttons).toEqual([1, 0, 0]);

    cards[0].querySelector('button').click();
    const popup = Swal.getPopup();
    expect(popup.querySelector('.ql-editor').textContent).toBe('Rent May');
    expect(popup.querySelector('[onerror]')).toBeNull();
  });

  it('should choose the columns from the options menu', () => {
    fixture.nativeElement.querySelector('[title="View Options"]').click();
    fixture.detectChanges();
    // The menu opens in an overlay outside the component
    const items =
      document.querySelectorAll<HTMLElement>('button[mat-menu-item]');
    expect(items.length).toBe(4);
    const panel = document.querySelector('.journal-view-menu');
    expect(getComputedStyle(panel).backgroundColor).toBe('rgb(255, 255, 255)');

    items[2].click();
    expect(component.columns).toBe(3);
  });

  it('should remember the columns of each page in one object', () => {
    component.SetColumns(3);
    create('periodJournals');
    expect(component.columns).toBe(1);
    component.SetColumns(2);

    create('journals');
    expect(component.columns).toBe(3);
    expect(JSON.parse(localStorage.getItem('journalListColumns'))).toEqual({
      journals: 3,
      periodJournals: 2,
    });
  });

  it('should ignore the old saved number', () => {
    localStorage.setItem('journalListColumns', '4');
    create();
    expect(component.columns).toBe(1);
    component.SetColumns(2);
    expect(localStorage.getItem('journalListColumns')).toBe('{"journals":2}');
  });
});
