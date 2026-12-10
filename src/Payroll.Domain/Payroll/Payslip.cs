namespace Payroll.Domain.Payroll;

public sealed record PayslipLine(string Name, decimal Amount);

public sealed record Payslip(
    int EmployeeId,
    string EmployeeName,
    string JobTitle,
    string Department,
    PayrollPeriod Period,
    decimal BaseSalary,
    IReadOnlyList<PayslipLine> Allowances,
    decimal GrossSalary,
    IReadOnlyList<PayslipLine> Deductions,
    decimal TotalDeductions,
    decimal NetSalary);
