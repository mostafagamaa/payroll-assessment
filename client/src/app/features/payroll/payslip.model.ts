export interface PayslipLine {
  name: string;
  amount: number;
}

export interface Payslip {
  employeeId: number;
  employeeName: string;
  jobTitle: string;
  department: string;
  month: string;
  baseSalary: number;
  allowances: PayslipLine[];
  grossSalary: number;
  deductions: PayslipLine[];
  totalDeductions: number;
  netSalary: number;
}
