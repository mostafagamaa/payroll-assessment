using Payroll.Domain.Common;

namespace Payroll.Domain.Payroll;

/// <summary>
/// Progressive (marginal) tax: each slice of income is taxed only at its own bracket's rate.
/// Income exactly on a boundary belongs to the lower bracket (upper limits are inclusive).
/// </summary>
public sealed class ProgressiveTaxSchedule
{
    private readonly IReadOnlyList<TaxBracket> _brackets;

    public ProgressiveTaxSchedule(IEnumerable<TaxBracket> brackets)
    {
        var bracketList = brackets.ToList();
        var errors = GetValidationErrors(bracketList);
        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors), nameof(brackets));
        }

        _brackets = bracketList;
    }

    public decimal CalculateTax(decimal taxableIncome)
    {
        decimal tax = 0;
        decimal lowerLimit = 0;

        foreach (var bracket in _brackets)
        {
            if (taxableIncome <= lowerLimit)
            {
                break;
            }

            var upperLimit = bracket.UpTo ?? decimal.MaxValue;
            var incomeInBracket = Math.Min(taxableIncome, upperLimit) - lowerLimit;
            tax += incomeInBracket * bracket.Rate;
            lowerLimit = upperLimit;
        }

        return MoneyRounding.Round(tax);
    }

    public static IReadOnlyList<string> GetValidationErrors(IReadOnlyList<TaxBracket> brackets)
    {
        var errors = new List<string>();
        if (brackets.Count == 0)
        {
            errors.Add("At least one tax bracket is required.");
            return errors;
        }

        decimal previousLimit = 0;
        for (var index = 0; index < brackets.Count; index++)
        {
            var bracket = brackets[index];
            var isLast = index == brackets.Count - 1;

            if (bracket.Rate is < 0 or > 1)
            {
                errors.Add($"Tax bracket {index + 1}: rate must be between 0 and 1.");
            }

            if (isLast && bracket.UpTo is not null)
            {
                errors.Add("The last tax bracket must have no upper limit.");
            }

            if (!isLast && (bracket.UpTo is null || bracket.UpTo <= previousLimit))
            {
                errors.Add($"Tax bracket {index + 1}: upper limit must be set and greater than the previous one.");
            }

            previousLimit = bracket.UpTo ?? previousLimit;
        }

        return errors;
    }
}
