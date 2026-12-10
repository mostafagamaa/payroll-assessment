import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { problemMessage, toProblemDetails } from '../../core/http/problem-details';
import { FieldError } from '../../shared/field-error';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, FieldError],
  template: `
    <section class="login">
      <div class="login-art">
        <p class="overline">Payroll ledger</p>
        <div>
          <h1>Every salary,<br /><em>accounted for.</em></h1>
          <p>Keep employee records and issue monthly payslips from one register.</p>
        </div>
        <p class="overline">Employee management · Payroll</p>
      </div>

      <div class="login-panel">
      <form class="login-form" [formGroup]="form" (ngSubmit)="login()" novalidate>
        <div>
          <p class="overline">Welcome back</p>
          <h2>Sign in</h2>
        </div>
        @if (errorMessage(); as message) {
          <div class="alert alert-error" role="alert">{{ message }}</div>
        }
        <label class="field">
          <span>Username</span>
          <input formControlName="username" autocomplete="username" />
          <app-field-error [control]="form.controls.username" />
        </label>
        <label class="field">
          <span>Password</span>
          <input type="password" formControlName="password" autocomplete="current-password" />
          <app-field-error [control]="form.controls.password" />
        </label>
        <button type="submit" class="btn btn-primary" [disabled]="busy()">{{ busy() ? 'Signing in…' : 'Sign in' }}</button>
      </form>
      </div>
    </section>
  `,
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly form = inject(NonNullableFormBuilder).group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });
  readonly busy = signal(false);
  readonly errorMessage = signal<string | null>(null);

  login(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.busy.set(true);
    const { username, password } = this.form.getRawValue();
    this.auth.login(username, password).subscribe({
      next: () => void this.router.navigateByUrl(this.auth.homeUrl()),
      error: (error: unknown) => {
        this.busy.set(false);
        this.errorMessage.set(problemMessage(toProblemDetails(error)));
      },
    });
  }
}
