import { Component, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { DecimalPipe } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, combineLatest, of, startWith, switchMap, tap } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { problemMessage, toProblemDetails } from '../../../core/http/problem-details';
import { currentMonthIso } from '../../../shared/validators';
import { PayrollApi } from '../payroll.api';
import { Payslip } from '../payslip.model';

/** Displays a payslip calculated by the API; no payroll logic lives in the client. */
@Component({
  selector: 'app-payslip-view',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './payslip-view.html',
})
export class PayslipView {
  private readonly api = inject(PayrollApi);
  readonly auth = inject(AuthService);

  /** Route parameter. */
  readonly id = input.required<string>();

  readonly month = new FormControl(currentMonthIso(), { nonNullable: true });
  readonly payslip = signal<Payslip | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly loading = signal(false);

  constructor() {
    combineLatest([toObservable(this.id), this.month.valueChanges.pipe(startWith(this.month.value))])
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.errorMessage.set(null);
        }),
        switchMap(([id, month]) =>
          this.api.getPayslip(Number(id), month).pipe(
            catchError((error: unknown) => {
              this.errorMessage.set(problemMessage(toProblemDetails(error)));
              return of(null);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((payslip) => {
        this.loading.set(false);
        this.payslip.set(payslip);
      });
  }
}
