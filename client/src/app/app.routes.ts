import { Routes } from '@angular/router';
import { authGuard, homeRedirectGuard, hrGuard } from './core/auth/auth.guards';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login').then((m) => m.Login) },
  {
    path: 'employees',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        canActivate: [hrGuard],
        loadComponent: () => import('./features/employees/employee-list/employee-list').then((m) => m.EmployeeList),
      },
      {
        path: 'new',
        canActivate: [hrGuard],
        loadComponent: () => import('./features/employees/employee-form/employee-form').then((m) => m.EmployeeForm),
      },
      {
        path: ':id/edit',
        canActivate: [hrGuard],
        loadComponent: () => import('./features/employees/employee-form/employee-form').then((m) => m.EmployeeForm),
      },
      {
        path: ':id/payslip',
        loadComponent: () => import('./features/payroll/payslip-view/payslip-view').then((m) => m.PayslipView),
      },
    ],
  },
  { path: '**', canActivate: [homeRedirectGuard], children: [] },
];
