using FluentValidation;
using Payroll.Application.Common;
using Payroll.Application.Payslips;
using Payroll.Domain.Payroll;
using Payroll.Domain.Users;

namespace Payroll.UnitTests.Payslips;

public sealed class PayslipServiceTests
{
    private readonly InMemoryEmployeeRepository _repository = new();
    private readonly PayrollCalculator _calculator = new([]);

    public PayslipServiceTests() => _repository.Add(EmployeeFactory.Create(baseSalary: 9000m));

    private PayslipService CreateService(FakeCurrentUser user) => new(_repository, _calculator, user);

    [Fact]
    public async Task Hr_CanViewAnyPayslip()
    {
        var payslip = await CreateService(new FakeCurrentUser(Roles.Hr)).GetPayslipAsync(1, "2026-03", default);

        Assert.Equal("2026-03", payslip.Month);
        Assert.Equal(9000m, payslip.NetSalary);
    }

    [Fact]
    public async Task Employee_CanViewOwnPayslip()
    {
        var payslip = await CreateService(new FakeCurrentUser(Roles.Employee, employeeId: 1)).GetPayslipAsync(1, "2026-03", default);

        Assert.Equal(1, payslip.EmployeeId);
    }

    [Fact]
    public async Task Employee_CannotViewAnotherEmployeesPayslip() =>
        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            CreateService(new FakeCurrentUser(Roles.Employee, employeeId: 2)).GetPayslipAsync(1, "2026-03", default));

    [Fact]
    public async Task InvalidMonth_ThrowsValidation() =>
        await Assert.ThrowsAsync<ValidationException>(() =>
            CreateService(new FakeCurrentUser(Roles.Hr)).GetPayslipAsync(1, "March", default));

    [Fact]
    public async Task UnknownEmployee_ThrowsNotFound() =>
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(new FakeCurrentUser(Roles.Hr)).GetPayslipAsync(99, "2026-03", default));
}
