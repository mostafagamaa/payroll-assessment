using System.Globalization;

namespace Payroll.Domain.Payroll;

/// <summary>A calendar month, written as "yyyy-MM" (e.g. 2026-03).</summary>
public readonly record struct PayrollPeriod
{
    private const string Format = "yyyy-MM";

    public PayrollPeriod(int year, int month)
    {
        FirstDay = new DateOnly(year, month, 1);
    }

    public DateOnly FirstDay { get; }
    public DateOnly LastDay => FirstDay.AddMonths(1).AddDays(-1);

    public static bool TryParse(string? value, out PayrollPeriod period)
    {
        period = default;
        if (!DateOnly.TryParseExact(value, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return false;
        }

        period = new PayrollPeriod(date.Year, date.Month);
        return true;
    }

    public override string ToString() => FirstDay.ToString(Format, CultureInfo.InvariantCulture);
}
