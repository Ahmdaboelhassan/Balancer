import { Component, OnInit } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { PeriodService } from '../../../Services/period.service';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Period } from '../../../Interfaces/Response/Period';
import { finalize } from 'rxjs';
import { CreatePeriod } from '../../../Interfaces/Request/CreatePeriod';
import Swal from 'sweetalert2';
import { environment } from '../../../../environments/environment';
import { QuillEditorComponent, QuillModules } from 'ngx-quill';

@Component({
  selector: 'app-create-period',
  imports: [ReactiveFormsModule, RouterLink, QuillEditorComponent],
  templateUrl: './create-period.component.html',
  styleUrl: './create-period.component.css',
})
export class CreatePeriodComponent implements OnInit {
  isEdit = false;
  periodForm!: FormGroup;
  period: Period | any;
  editorModules: QuillModules = {
    toolbar: [
      [{ size: ['small', false, 'large', 'huge'] }],
      [{ color: [] }],
      ['bold', 'italic', 'underline', 'strike'],
      [{ direction: 'rtl' }],
      ['clean'],
    ],
  };

  constructor(
    private titleService: Title,
    private periodService: PeriodService,
    private route: ActivatedRoute,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe((params) => {
      if (params['id']) {
        this.isEdit = true;
        this.getPeriod(+params['id']);
      } else {
        this.getPeriod();
      }
    });

    if (this.isEdit) {
      this.titleService.setTitle('Edit Period');
    } else {
      this.titleService.setTitle('Create Period');
    }
  }

  getPeriod(id?: number) {
    if (id) {
      this.periodService
        .GetPeriodDetail(id)
        .pipe(finalize(() => this.intializeForm()))
        .subscribe((period) => {
          this.period = period;
        });
    } else {
      this.periodService
        .GetCreatePeriod()
        .pipe(finalize(() => this.intializeForm()))
        .subscribe((period) => {
          this.period = period;
        });
    }
  }

  intializeForm() {
    this.periodForm = new FormGroup({
      id: new FormControl(this.period.id),
      name: new FormControl(this.period.name),
      totalAmount: new FormControl({
        value: this.period.totalAmount,
        disabled: true,
      }),
      from: new FormControl(this.parseDate(this.period.from)),
      to: new FormControl(this.parseDate(this.period.to)),
      createdAt: new FormControl({
        value: this.period.createdAt,
        disabled: true,
      }),
      lastUpdatedAt: new FormControl({
        value: this.period.lastUpdatedAt,
        disabled: true,
      }),
      daysCount: new FormControl(this.period?.daysCount),
      isCurrent: new FormControl({
        value: this.period?.isCurrent ?? false,
        disabled: this.isEdit && this.period?.isCurrent === true,
      }),
      periodBudget: new FormControl(this.period?.periodBudget),
      notes: new FormControl(this.notesToHtml(this.period.notes)),
    });
  }

  // Notes saved before the rich text editor are plain text; keep their line breaks
  notesToHtml(notes: string | null) {
    if (!notes || /<\/(p|ol|ul|h[1-6]|blockquote|pre|div)>/i.test(notes)) {
      return notes;
    }
    return notes
      .split(/\r?\n/)
      .map((line) => {
        const p = document.createElement('p');
        p.textContent = line;
        return line ? p.outerHTML : '<p><br></p>';
      })
      .join('');
  }

  parseDate(date: string) {
    if (date) {
      return date.split('T')[0];
    }
    return '';
  }

  Submit() {
    const formValue = this.periodForm.getRawValue();
    const createModel: CreatePeriod = {
      id: formValue.id,
      from: formValue.from,
      to: formValue.to,
      daysCount: formValue.daysCount,
      isCurrent: formValue.isCurrent,
      notes: formValue.notes,
      periodBudget: formValue.periodBudget,
    };

    if (this.isEdit) {
      this.periodService.EditPeriod(createModel).subscribe({
        next: (response) => {
          Swal.fire({
            title: 'Edit Period',
            text: response.message,
            icon: 'success',
            showConfirmButton: false,
            timer: environment.sweetAlertTimeOut,
          });
        },
        error: (error) => {
          Swal.fire({
            title: 'Edit Period',
            text: error.error.message,
            icon: 'error',
            showConfirmButton: true,
          });
        },
      });
    } else {
      this.periodService.CreatePeriod(createModel).subscribe({
        next: (response) => {
          Swal.fire({
            title: 'Create Period',
            text: response.message,
            icon: 'success',
            showConfirmButton: false,
            timer: environment.sweetAlertTimeOut,
          }).then(() => {
            this.router.navigate(['/Period', 'List']);
          });
        },
        error: (error) => {
          Swal.fire({
            title: 'Create Period',
            text: error.error.message,
            icon: 'error',
            showConfirmButton: true,
          });
        },
      });
    }
  }

  DeletePeriod() {
    Swal.fire({
      title: 'Are you sure?',
      text: 'Are you sure you want to delete this period?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, delete it!',
      cancelButtonText: 'Cancel',
    }).then((result) => {
      if (result.isConfirmed) {
        this.periodService.DeletePeriod(this.period.id).subscribe({
          next: (response) => {
            Swal.fire({
              title: 'Delete Period',
              text: response.message,
              icon: 'success',
              showConfirmButton: false,
              timer: environment.sweetAlertTimeOut,
            }).then(() => {
              this.router.navigate(['/Period', 'List']);
            });
          },
          error: (error) => {
            Swal.fire({
              title: 'Delete Period',
              text: error.error.message,
              icon: 'error',
              showConfirmButton: true,
            });
          },
        });
      }
    });
  }
}
