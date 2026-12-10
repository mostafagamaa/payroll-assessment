using Payroll.Domain.Employees;

namespace Payroll.Domain.Payroll;

public sealed record PayrollContext(Employee Employee, PayrollPeriod Period, decimal BaseSalary, decimal GrossSalary);

/// <summary>Strategy for one kind of deduction. Register a new implementation to add a deduction type.</summary>
public interface IDeductionRule
{
    IEnumerable<PayslipLine> Calculate(PayrollContext context);
}

public sealed class SocialInsuranceRule(SocialInsurancePolicy policy) : IDeductionRule
{
    public const string LineName = "Social insurance";

    public IEnumerable<PayslipLine> Calculate(PayrollContext context)
    {
        var contribution = context.BaseSalary * policy.Rate;
        if (policy.MonthlyCap is { } cap)
        {
            contribution = Math.Min(contribution, cap);
        }

        yield return new PayslipLine(LineName, contribution);
    }
}

/// <summary>Income tax on gross salary (base + allowances), using the configured progressive brackets.</summary>
public sealed class IncomeTaxRule(ProgressiveTaxSchedule taxSchedule) : IDeductionRule
{
    public const string LineName = "Income tax";

    public IEnumerable<PayslipLine> Calculate(PayrollContext context)
    {
        yield return new PayslipLine(LineName, taxSchedule.CalculateTax(context.GrossSalary));
    }
}

/// <summary>The employee's own recurring deductions (e.g. loan repayment).</summary>
public sealed class EmployeeDeductionsRule : IDeductionRule
{
    public IEnumerable<PayslipLine> Calculate(PayrollContext context) =>
        context.Employee.Deductions.Select(deduction => new PayslipLine(deduction.Name, deduction.Amount));
}
