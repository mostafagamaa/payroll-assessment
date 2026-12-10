export type EmployeeStatus = 'Active' | 'Inactive';

export const EMPLOYEE_STATUSES: readonly EmployeeStatus[] = ['Active', 'Inactive'];

export interface PayItem {
  name: string;
  amount: number;
}

export interface Employee {
  id: number;
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseMonthlySalary: number;
  status: EmployeeStatus;
  allowances: PayItem[];
  deductions: PayItem[];
}

export type EmployeeRequest = Omit<Employee, 'id'>;

export interface EmployeeSearch {
  search?: string;
  department?: string;
  status?: EmployeeStatus | '';
  page: number;
  pageSize: number;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
