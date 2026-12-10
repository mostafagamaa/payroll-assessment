using Payroll.Domain.Payroll;

namespace Payroll.UnitTests.Payroll;

public sealed class PayrollPeriodAndPolicyTests
{
    [Fact]
    public void TryParse_ValidMonth_ReturnsFirstAndLastDay()
    {
        Assert.True(PayrollPeriod.TryParse("2024-02", out var period));
        Assert.Equal(new DateOnly(2024, 2, 1), period.FirstDay);
        Assert.Equal(new DateOnly(2024, 2, 29), period.LastDay);
        Assert.Equal("2024-02", period.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2026-13")]
    [InlineData("2026/03")]
    [InlineData("03-2026")]
    [InlineData("2026-03-01")]
    public void TryParse_InvalidMonth_ReturnsFalse(string? value) =>
        Assert.False(PayrollPeriod.TryParse(value, out _));

    [Fact]
    public void Policy_WithInvalidInsuranceSettings_ReportsErrors()
    {
        var policy = new PayrollPolicy
        {
            TaxBrackets = [new TaxBracket { Rate = 0.1m }],
            SocialInsurance = new SocialInsurancePolicy { Rate = 2m, MonthlyCap = -1m }
        };

        Assert.Equal(2, policy.GetValidationErrors().Count);
    }
}
