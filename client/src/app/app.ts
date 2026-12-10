import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="shell" [class.shell--bare]="!auth.session()">
      @if (auth.session(); as session) {
        <aside class="rail">
          <div class="brand">
            <span class="brand-mark" aria-hidden="true">P/L</span>
            <span>Payroll <em>ledger</em></span>
          </div>

          <nav aria-label="Main">
            @if (auth.isHr()) {
              <a routerLink="/employees" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }"><span>01</span>Employees</a>
              <a routerLink="/employees/new" routerLinkActive="active"><span>02</span>Add employee</a>
            } @else {
              <a [routerLink]="auth.homeUrl()" routerLinkActive="active"><span>01</span>My payslip</a>
            }
          </nav>

          <div class="account">
            <strong>{{ session.username }}</strong>
            <span class="role">{{ session.role }}</span>
            <button type="button" (click)="auth.logout()">Sign out</button>
          </div>
        </aside>
      }
      <main class="content">
        <router-outlet />
      </main>
    </div>
  `,
})
export class App {
  readonly auth = inject(AuthService);
}
