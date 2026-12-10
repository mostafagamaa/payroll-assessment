import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

export type Role = 'HR' | 'Employee';

export interface Session {
  accessToken: string;
  expiresAt: string;
  username: string;
  role: Role;
  employeeId: number | null;
}

const STORAGE_KEY = 'payroll.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly sessionState = signal<Session | null>(this.restoreSession());

  readonly session = this.sessionState.asReadonly();
  readonly isAuthenticated = computed(() => this.sessionState() !== null);
  readonly isHr = computed(() => this.sessionState()?.role === 'HR');

  login(username: string, password: string): Observable<Session> {
    return this.http
      .post<Session>('/api/auth/login', { username, password })
      .pipe(tap((session) => this.saveSession(session)));
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.sessionState.set(null);
    void this.router.navigate(['/login']);
  }

  /** Landing page for the signed-in role. */
  homeUrl(): string {
    const session = this.sessionState();
    if (!session) {
      return '/login';
    }
    return session.role === 'HR' ? '/employees' : `/employees/${session.employeeId}/payslip`;
  }

  private saveSession(session: Session): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.sessionState.set(session);
  }

  private restoreSession(): Session | null {
    const stored = localStorage.getItem(STORAGE_KEY);
    if (!stored) {
      return null;
    }
    const session = JSON.parse(stored) as Session;
    return new Date(session.expiresAt) > new Date() ? session : null;
  }
}
