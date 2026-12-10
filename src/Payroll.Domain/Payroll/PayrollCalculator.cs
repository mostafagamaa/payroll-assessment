using Payroll.Domain.Common;
using Payroll.Domain.Employees;

namespace Payroll.Domain.Payroll;

public interface IPayrollCalculator
{
    Payslip Calculate(Employee employee, PayrollPeriod period);
}

/// <summary>
/// Builds a payslip: gross = base + allowances, then every registered <see cref="IDeductionRule"/>
/// adds its lines. New deduction types are added as new rules without changing this class.
/// Every line is rounded first, so totals always equal the sum of the lines shown.
/// </summary>
public sealed class PayrollCalculator(IEnumerable<IDeductionRule> deductionRules) : IPayrollCalculator
{
    public Payslip Calculate(Employee employee, PayrollPeriod period)
    {
        EnsureEmployeeIsPayable(employee, period);

        var baseSalary = MoneyRounding.Round(employee.BaseMonthlySalary);
        var allowances = employee.Allowances
            .Select(allowance => new PayslipLine(allowance.Name, MoneyRounding.Round(allowance.Amount)))
            .ToList();
        var grossSalary = baseSalary + allowances.Sum(line => line.Amount);

        var context = new PayrollContext(employee, period, baseSalary, grossSalary);
        var deductions = deductionRules
            .SelectMany(rule => rule.Calculate(context))
            .Select(line => line with { Amount = MoneyRounding.Round(line.Amount) })
            .ToList();
        var totalDeductions = deductions.Sum(line => line.Amount);

        var netSalary = grossSalary - totalDeductions;
        if (netSalary < 0)
        {
            throw new BusinessRuleViolationException(
                $"Total deductions ({totalDeductions}) exceed gross salary ({grossSalary}) for {period}.");
        }

        return new Payslip(
            employee.Id,
            employee.FullName,
            employee.JobTitle,
            employee.Department,
            period,
            baseSalary,
            allowances,
            grossSalary,
            deductions,
            totalDeductions,
            netSalary);
    }

    private static void EnsureEmployeeIsPayable(Employee employee, PayrollPeriod period)
    {
        if (!employee.IsActive)
        {
            throw new BusinessRuleViolationException("Payslips can only be generated for active employees.");
        }

        if (period.LastDay < employee.HireDate)
        {
            throw new BusinessRuleViolationException(
                $"The employee was hired on {employee.HireDate:yyyy-MM-dd}, after the period {period}.");
        }
    }
}
