namespace Payroll.Domain.Common;

/// <summary>
/// Single rounding rule for all money values: 2 decimal places, midpoint away from zero (0.005 -> 0.01).
/// Money is always <see cref="decimal"/> (base-10, exact for currency) and never double.
/// </summary>
public static class MoneyRounding
{
    public const int DecimalPlaces = 2;

    public static decimal Round(decimal amount) =>
        Math.Round(amount, DecimalPlaces, MidpointRounding.AwayFromZero);
}
