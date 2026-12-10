using FluentValidation;
using FluentValidation.Results;
using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Domain.Payroll;
using Payroll.Domain.Users;

namespace Payroll.Application.Payslips;

public sealed record PayslipDto(
    int EmployeeId,
    string EmployeeName,
    string JobTitle,
    string Department,
    string Month,
    decimal BaseSalary,
    IReadOnlyList<PayslipLine> Allowances,
    decimal GrossSalary,
    IReadOnlyList<PayslipLine> Deductions,
    decimal TotalDeductions,
    decimal NetSalary);

public interface IPayslipService
{
    Task<PayslipDto> GetPayslipAsync(int employeeId, string? month, CancellationToken cancellationToken);
}

public sealed class PayslipService(
    IEmployeeRepository employees,
    IPayrollCalculator payrollCalculator,
    ICurrentUser currentUser) : IPayslipService
{
    public async Task<PayslipDto> GetPayslipAsync(int employeeId, string? month, CancellationToken cancellationToken)
    {
        EnsureCallerCanViewPayslip(employeeId);

        if (!PayrollPeriod.TryParse(month, out var period))
        {
            throw new ValidationException([new ValidationFailure("month", "Month must be in the format yyyy-MM, e.g. 2026-03.")]);
        }

        var employee = await employees.GetByIdAsync(employeeId, cancellationToken)
            ?? throw new NotFoundException("Employee", employeeId);

        var payslip = payrollCalculator.Calculate(employee, period);
        return new PayslipDto(
            payslip.EmployeeId,
            payslip.EmployeeName,
            payslip.JobTitle,
            payslip.Department,
            payslip.Period.ToString(),
            payslip.BaseSalary,
            payslip.Allowances,
            payslip.GrossSalary,
            payslip.Deductions,
            payslip.TotalDeductions,
            payslip.NetSalary);
    }

    private void EnsureCallerCanViewPayslip(int employeeId)
    {
        if (currentUser.IsInRole(Roles.Hr) || currentUser.EmployeeId == employeeId)
        {
            return;
        }

        throw new ForbiddenAccessException("You can only view your own payslip.");
    }
}
