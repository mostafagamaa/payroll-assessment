using Payroll.Application.Employees;
using Payroll.Domain.Employees;

namespace Payroll.UnitTests.Employees;

public sealed class EmployeeRequestValidatorTests
{
    private static readonly DateOnly Today = new(2026, 3, 15);
    private readonly EmployeeRequestValidator _validator = new(new FixedClock(Today));

    private static EmployeeRequest Valid => EmployeeFactory.ValidRequest();

    private void AssertInvalid(EmployeeRequest request, string property)
    {
        var result = _validator.Validate(request);
        Assert.Contains(result.Errors, e => e.PropertyName.StartsWith(property));
    }

    [Fact]
    public void ValidRequest_Passes() => Assert.True(_validator.Validate(Valid).IsValid);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FullName_IsRequired(string name) => AssertInvalid(Valid with { FullName = name }, "FullName");

    [Fact]
    public void FullName_AtMaxLength_Passes() =>
        Assert.True(_validator.Validate(Valid with { FullName = new string('a', 100) }).IsValid);

    [Fact]
    public void FullName_OverMaxLength_Fails() => AssertInvalid(Valid with { FullName = new string('a', 101) }, "FullName");

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("missing-at.example.com")]
    public void Email_MustBePresentAndValid(string email) => AssertInvalid(Valid with { Email = email }, "Email");

    [Fact]
    public void JobTitle_IsRequired() => AssertInvalid(Valid with { JobTitle = "" }, "JobTitle");

    [Fact]
    public void Department_IsRequired() => AssertInvalid(Valid with { Department = "" }, "Department");

    [Fact]
    public void HireDate_Today_Passes() => Assert.True(_validator.Validate(Valid with { HireDate = Today }).IsValid);

    [Fact]
    public void HireDate_InFuture_Fails() => AssertInvalid(Valid with { HireDate = Today.AddDays(1) }, "HireDate");

    [Fact]
    public void HireDate_Missing_Fails() => AssertInvalid(Valid with { HireDate = default }, "HireDate");

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void BaseMonthlySalary_MustBeGreaterThanZero(decimal salary) =>
        AssertInvalid(Valid with { BaseMonthlySalary = salary }, "BaseMonthlySalary");

    [Fact]
    public void BaseMonthlySalary_SmallestPositiveAmount_Passes() =>
        Assert.True(_validator.Validate(Valid with { BaseMonthlySalary = 0.01m }).IsValid);

    [Fact]
    public void Status_UnknownValue_Fails() => AssertInvalid(Valid with { Status = (EmployeeStatus)99 }, "Status");

    [Fact]
    public void Allowance_WithNonPositiveAmount_Fails() =>
        AssertInvalid(Valid with { Allowances = [new PayItemDto("Transport", 0m)] }, "Allowances");

    [Fact]
    public void Deduction_WithoutName_Fails() =>
        AssertInvalid(Valid with { Deductions = [new PayItemDto("", 100m)] }, "Deductions");

    [Fact]
    public void NullPayItemLists_AreTreatedAsEmpty() =>
        Assert.True(_validator.Validate(Valid with { Allowances = null, Deductions = null }).IsValid);
}
