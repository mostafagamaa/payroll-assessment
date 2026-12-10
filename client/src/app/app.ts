import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="app-header">
      <span class="brand">Payroll</span>
      @if (auth.session(); as session) {
        <nav>
          @if (auth.isHr()) {
            <a routerLink="/employees" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Employees</a>
          } @else {
            <a [routerLink]="auth.homeUrl()" routerLinkActive="active">My payslip</a>
          }
        </nav>
        <span class="user">{{ session.username }} ({{ session.role }})</span>
        <button type="button" class="btn btn-small" (click)="auth.logout()">Sign out</button>
      }
    </header>
    <main>
      <router-outlet />
    </main>
  `,
})
export class App {
  readonly auth = inject(AuthService);
}
