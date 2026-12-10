namespace Payroll.Domain.Employees;

/// <summary>A named fixed monthly amount, used for both allowances and recurring deductions.</summary>
public sealed record PayItem(string Name, decimal Amount);
