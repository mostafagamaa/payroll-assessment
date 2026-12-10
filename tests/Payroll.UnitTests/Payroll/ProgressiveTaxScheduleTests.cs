using Payroll.Domain.Payroll;

namespace Payroll.UnitTests.Payroll;

public sealed class ProgressiveTaxScheduleTests
{
    // 0% up to 5,000 | 10% up to 15,000 | 20% above
    private static readonly ProgressiveTaxSchedule Schedule = new(
    [
        new TaxBracket { UpTo = 5000m, Rate = 0m },
        new TaxBracket { UpTo = 15000m, Rate = 0.10m },
        new TaxBracket { UpTo = null, Rate = 0.20m }
    ]);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-100, 0)]
    [InlineData(4999.99, 0)]
    [InlineData(5000, 0)]                 // exactly on the first boundary: still 0%
    [InlineData(5000.01, 0)]              // 0.001 rounds down to 0.00
    [InlineData(5000.05, 0.01)]           // 0.005 rounds away from zero to 0.01
    [InlineData(15000, 1000)]             // exactly on the second boundary
    [InlineData(15001, 1000.20)]
    [InlineData(21500, 2300)]
    public void CalculateTax_AppliesEachRateOnlyToItsOwnSlice(decimal income, decimal expectedTax)
    {
        Assert.Equal(expectedTax, Schedule.CalculateTax(income));
    }

    [Fact]
    public void CalculateTax_WithSingleUnboundedBracket_IsFlatTax()
    {
        var flat = new ProgressiveTaxSchedule([new TaxBracket { Rate = 0.15m }]);

        Assert.Equal(1500m, flat.CalculateTax(10000m));
    }

    [Fact]
    public void Constructor_RejectsEmptyBrackets() =>
        Assert.Throws<ArgumentException>(() => new ProgressiveTaxSchedule([]));

    [Fact]
    public void Constructor_RejectsBoundedLastBracket() =>
        Assert.Throws<ArgumentException>(() => new ProgressiveTaxSchedule([new TaxBracket { UpTo = 1000m, Rate = 0.1m }]));

    [Fact]
    public void Constructor_RejectsLimitsThatDoNotIncrease() =>
        Assert.Throws<ArgumentException>(() => new ProgressiveTaxSchedule(
        [
            new TaxBracket { UpTo = 5000m, Rate = 0m },
            new TaxBracket { UpTo = 5000m, Rate = 0.1m },
            new TaxBracket { Rate = 0.2m }
        ]));

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.5)]
    public void Constructor_RejectsRatesOutsideZeroToOne(decimal rate) =>
        Assert.Throws<ArgumentException>(() => new ProgressiveTaxSchedule([new TaxBracket { Rate = rate }]));
}
