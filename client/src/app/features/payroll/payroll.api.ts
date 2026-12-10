import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Payslip } from './payslip.model';

@Injectable({ providedIn: 'root' })
export class PayrollApi {
  private readonly http = inject(HttpClient);

  getPayslip(employeeId: number, month: string): Observable<Payslip> {
    return this.http.get<Payslip>(`/api/employees/${employeeId}/payslip`, { params: { month } });
  }
}
