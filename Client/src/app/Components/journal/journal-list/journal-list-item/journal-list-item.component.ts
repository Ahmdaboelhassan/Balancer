import { Component, inject, Input, SecurityContext } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { JournalListItem } from '../../../../Interfaces/Response/JournalListItem';
import { RouterLink } from '@angular/router';
import { NgClass } from '@angular/common';
import Swal from 'sweetalert2';

type JournalStyle = {
  icon: string;
  color: string;
};

@Component({
  selector: 'app-journal-list-item',
  imports: [RouterLink, NgClass],
  templateUrl: './journal-list-item.component.html',
  styleUrl: './journal-list-item.component.css',
  host: { class: 'block h-full' },
})
export class JournalListItemComponent {
  @Input() journal: JournalListItem | any;
  // Smaller text and stacked lines, for lists with more than one column
  @Input() compact = false;
  private sanitizer = inject(DomSanitizer);

  styleMap: Record<number, JournalStyle> = {
    1: { icon: 'fa-solid fa-square-plus', color: 'text-green-500' },
    2: { icon: 'fa-solid fa-square-minus', color: 'text-red-400' },
    3: { icon: 'fa-solid fa-thumbtack', color: 'text-blue-400' },
    4: {
      icon: 'fa-solid fa-reply fa-flip-horizontal',
      color: 'text-orange-400',
    },
    5: { icon: 'fa-solid fa-wallet', color: 'text-purple-400' },
  };

  get journalStyle(): JournalStyle {
    return (
      this.styleMap[this.journal.type] ?? {
        icon: 'fa-solid fa-circle-question',
        color: 'text-gray-400',
      }
    );
  }

  ShowDescription(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    // Swal doesn't sanitize its html, unlike Angular's innerHTML
    const html = this.sanitizer.sanitize(SecurityContext.HTML, this.journal.description);
    Swal.fire({
      titleText: this.journal.detail,
      html: `<div class="ql-snow"><div class="ql-editor !h-auto !p-0 text-base text-slate-700 break-words">${html}</div></div>`,
      showCloseButton: true,
      showConfirmButton: false,
    });
  }
}
