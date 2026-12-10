using Payroll.Domain.Common;
using Payroll.Domain.Employees;
using Payroll.Domain.Payroll;

namespace Payroll.UnitTests.Payroll;

public sealed class PayrollCalculatorTests
{
    private static readonly PayrollPeriod March2026 = new(2026, 3);

    private static PayrollCalculator CreateCalculator(decimal insuranceRate = 0.11m, decimal? insuranceCap = 1500m) =>
        new(
        [
            new SocialInsuranceRule(new SocialInsurancePolicy { Rate = insuranceRate, MonthlyCap = insuranceCap }),
            new IncomeTaxRule(new ProgressiveTaxSchedule(
            [
                new TaxBracket { UpTo = 5000m, Rate = 0m },
                new TaxBracket { UpTo = 15000m, Rate = 0.10m },
                new TaxBracket { Rate = 0.20m }
            ])),
            new EmployeeDeductionsRule()
        ]);

    private static decimal Line(Payslip payslip, string name) => payslip.Deductions.Single(d => d.Name == name).Amount;

    [Fact]
    public void Calculate_FullPayslip_ProducesExpectedAmounts()
    {
        var employee = EmployeeFactory.Create(
            baseSalary: 18000m,
            allowances: [new PayItem("Transport", 1000m), new PayItem("Housing", 2500m)],
            deductions: [new PayItem("Loan", 750m)]);

        var payslip = CreateCalculator().Calculate(employee, March2026);

        Assert.Equal(21500m, payslip.GrossSalary);
        Assert.Equal(1500m, Line(payslip, SocialInsuranceRule.LineName));   // 1,980 capped at 1,500
        Assert.Equal(2300m, Line(payslip, IncomeTaxRule.LineName));         // 0 + 1,000 + 1,300
        Assert.Equal(750m, Line(payslip, "Loan"));
        Assert.Equal(4550m, payslip.TotalDeductions);
        Assert.Equal(16950m, payslip.NetSalary);
    }

    [Fact]
    public void Calculate_WithZeroAllowances_GrossEqualsBaseSalary()
    {
        var payslip = CreateCalculator().Calculate(EmployeeFactory.Create(baseSalary: 8000m), March2026);

        Assert.Empty(payslip.Allowances);
        Assert.Equal(8000m, payslip.GrossSalary);
    }

    [Fact]
    public void Calculate_SalaryExactlyOnBracketBoundary_IsTaxedAtLowerBracketOnly()
    {
        var payslip = CreateCalculator().Calculate(EmployeeFactory.Create(baseSalary: 5000m), March2026);

        Assert.Equal(0m, Line(payslip, IncomeTaxRule.LineName));
    }

    [Fact]
    public void Calculate_InsuranceBelowCap_IsNotCapped()
    {
        var payslip = CreateCalculator().Calculate(EmployeeFactory.Create(baseSalary: 10000m), March2026);

        Assert.Equal(1100m, Line(payslip, SocialInsuranceRule.LineName));
    }

    [Fact]
    public void Calculate_InsuranceWithoutCap_UsesFullPercentage()
    {
        var payslip = CreateCalculator(insuranceCap: null).Calculate(EmployeeFactory.Create(baseSalary: 50000m), March2026);

        Assert.Equal(5500m, Line(payslip, SocialInsuranceRule.LineName));
    }

    [Fact]
    public void Calculate_InsuranceIsBasedOnBaseSalaryNotAllowances()
    {
        var employee = EmployeeFactory.Create(baseSalary: 1000m, allowances: [new PayItem("Housing", 5000m)]);

        var payslip = CreateCalculator().Calculate(employee, March2026);

        Assert.Equal(110m, Line(payslip, SocialInsuranceRule.LineName));
    }

    [Fact]
    public void Calculate_RoundsEachLineAwayFromZero_AndTotalsMatchLines()
    {
        // 1,234.55 * 0.11 = 135.8005 -> 135.80; tax 0 (below 5,000)
        var payslip = CreateCalculator().Calculate(EmployeeFactory.Create(baseSalary: 1234.55m), March2026);

        Assert.Equal(135.80m, Line(payslip, SocialInsuranceRule.LineName));
        Assert.Equal(payslip.Deductions.Sum(d => d.Amount), payslip.TotalDeductions);
        Assert.Equal(payslip.GrossSalary - payslip.TotalDeductions, payslip.NetSalary);
    }

    [Fact]
    public void Calculate_MidpointInsuranceAmount_RoundsUp()
    {
        // 10.05 * 0.5 = 5.025 -> 5.03 (away from zero, not banker's 5.02)
        var payslip = CreateCalculator(insuranceRate: 0.5m, insuranceCap: null)
            .Calculate(EmployeeFactory.Create(baseSalary: 10.05m), March2026);

        Assert.Equal(5.03m, Line(payslip, SocialInsuranceRule.LineName));
    }

    [Fact]
    public void Calculate_InactiveEmployee_Throws()
    {
        var employee = EmployeeFactory.Create(status: EmployeeStatus.Inactive);

        Assert.Throws<BusinessRuleViolationException>(() => CreateCalculator().Calculate(employee, March2026));
    }

    [Fact]
    public void Calculate_PeriodBeforeHireMonth_Throws()
    {
        var employee = EmployeeFactory.Create(hireDate: new DateOnly(2026, 4, 1));

        Assert.Throws<BusinessRuleViolationException>(() => CreateCalculator().Calculate(employee, March2026));
    }

    [Fact]
    public void Calculate_HiredDuringThePeriod_IsAllowed()
    {
        var employee = EmployeeFactory.Create(hireDate: new DateOnly(2026, 3, 31));

        var payslip = CreateCalculator().Calculate(employee, March2026);

        Assert.Equal(employee.BaseMonthlySalary, payslip.BaseSalary);
    }

    [Fact]
    public void Calculate_DeductionsExceedGross_Throws()
    {
        var employee = EmployeeFactory.Create(baseSalary: 1000m, deductions: [new PayItem("Loan", 5000m)]);

        Assert.Throws<BusinessRuleViolationException>(() => CreateCalculator().Calculate(employee, March2026));
    }

    [Fact]
    public void Calculate_WithNoRules_NetEqualsGross()
    {
        var payslip = new PayrollCalculator([]).Calculate(EmployeeFactory.Create(baseSalary: 7000m), March2026);

        Assert.Equal(7000m, payslip.NetSalary);
    }
}
