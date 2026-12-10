import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormArray, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { applyServerErrors, problemMessage, toProblemDetails } from '../../../core/http/problem-details';
import { FieldError } from '../../../shared/field-error';
import { notInFuture, positiveAmount, todayIso } from '../../../shared/validators';
import { EMPLOYEE_STATUSES, Employee, EmployeeRequest, EmployeeStatus, PayItem } from '../employee.model';
import { EmployeesApi } from '../employees.api';

type PayItemKind = 'allowances' | 'deductions';

/** Create and edit form. Rules mirror the API validators; the API stays the source of truth. */
@Component({
  selector: 'app-employee-form',
  imports: [ReactiveFormsModule, RouterLink, FieldError],
  templateUrl: './employee-form.html',
})
export class EmployeeForm implements OnInit {
  private readonly api = inject(EmployeesApi);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(NonNullableFormBuilder);

  /** Route parameter; absent when creating. */
  readonly id = input<string>();

  readonly statuses = EMPLOYEE_STATUSES;
  readonly maxHireDate = todayIso();
  readonly saving = signal(false);
  readonly errorMessages = signal<string[]>([]);

  readonly form = this.formBuilder.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(254)]],
    jobTitle: ['', [Validators.required, Validators.maxLength(100)]],
    department: ['', [Validators.required, Validators.maxLength(100)]],
    hireDate: ['', [Validators.required, notInFuture]],
    baseMonthlySalary: [null as number | null, [Validators.required, positiveAmount]],
    status: ['Active' as EmployeeStatus, Validators.required],
    allowances: this.formBuilder.array<ReturnType<EmployeeForm['createPayItemGroup']>>([]),
    deductions: this.formBuilder.array<ReturnType<EmployeeForm['createPayItemGroup']>>([]),
  });

  get isEdit(): boolean {
    return !!this.id();
  }

  ngOnInit(): void {
    if (this.isEdit) {
      this.api.get(Number(this.id())).subscribe({
        next: (employee) => this.fillForm(employee),
        error: (error: unknown) => this.errorMessages.set([problemMessage(toProblemDetails(error))]),
      });
    }
  }

  payItems(kind: PayItemKind): FormArray {
    return this.form.controls[kind];
  }

  addPayItem(kind: PayItemKind, item?: PayItem): void {
    this.form.controls[kind].push(this.createPayItemGroup(item));
  }

  removePayItem(kind: PayItemKind, index: number): void {
    this.form.controls[kind].removeAt(index);
  }

  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.saving.set(true);
    this.errorMessages.set([]);
    const request = this.form.getRawValue() as EmployeeRequest;
    const save$ = this.isEdit ? this.api.update(Number(this.id()), request) : this.api.create(request);

    save$.subscribe({
      next: () => void this.router.navigate(['/employees']),
      error: (error: unknown) => {
        this.saving.set(false);
        this.showServerError(error);
      },
    });
  }

  private showServerError(error: unknown): void {
    const problem = toProblemDetails(error);
    if (problem.status === 409) {
      this.form.controls.email.setErrors({ server: problemMessage(problem) });
      return;
    }
    const unmatched = applyServerErrors(this.form, problem);
    this.errorMessages.set(problem.errors ? unmatched : [problemMessage(problem)]);
  }

  private fillForm(employee: Employee): void {
    employee.allowances.forEach((item) => this.addPayItem('allowances', item));
    employee.deductions.forEach((item) => this.addPayItem('deductions', item));
    this.form.patchValue(employee);
  }

  private createPayItemGroup(item?: PayItem) {
    return this.formBuilder.group({
      name: [item?.name ?? '', [Validators.required, Validators.maxLength(50)]],
      amount: [item?.amount ?? (null as number | null), [Validators.required, positiveAmount]],
    });
  }
}
