import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DecimalPipe } from '@angular/common';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BehaviorSubject, catchError, debounceTime, of, switchMap, tap } from 'rxjs';
import { problemMessage, toProblemDetails } from '../../../core/http/problem-details';
import { EMPLOYEE_STATUSES, Employee, EmployeeSearch, EmployeeStatus, PagedResult } from '../employee.model';
import { EmployeesApi } from '../employees.api';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-employee-list',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './employee-list.html',
})
export class EmployeeList {
  private readonly api = inject(EmployeesApi);
  private readonly query$ = new BehaviorSubject<EmployeeSearch>({ page: 1, pageSize: PAGE_SIZE });

  readonly statuses = EMPLOYEE_STATUSES;
  readonly filters = inject(NonNullableFormBuilder).group({
    search: [''],
    department: [''],
    status: ['' as EmployeeStatus | ''],
  });
  readonly result = signal<PagedResult<Employee> | null>(null);
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  constructor() {
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(() => this.query$.next({ ...this.filters.getRawValue(), page: 1, pageSize: PAGE_SIZE }));

    this.query$
      .pipe(
        tap(() => this.loading.set(true)),
        switchMap((query) =>
          this.api.search(query).pipe(
            catchError((error: unknown) => {
              this.errorMessage.set(problemMessage(toProblemDetails(error)));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((result) => {
        this.loading.set(false);
        if (result) {
          this.result.set(result);
          this.errorMessage.set(null);
        }
      });
  }

  goToPage(page: number): void {
    this.query$.next({ ...this.query$.value, page });
  }

  delete(employee: Employee): void {
    if (!confirm(`Delete ${employee.fullName}?`)) {
      return;
    }
    this.api.delete(employee.id).subscribe({
      next: () => this.query$.next({ ...this.query$.value }),
      error: (error: unknown) => this.errorMessage.set(problemMessage(toProblemDetails(error))),
    });
  }
}
