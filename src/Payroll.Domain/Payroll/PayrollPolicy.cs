namespace Payroll.Domain.Payroll;

/// <summary>Payroll rules supplied by configuration (see "Payroll" section in appsettings.json).</summary>
public sealed class PayrollPolicy
{
    public List<TaxBracket> TaxBrackets { get; init; } = [];
    public SocialInsurancePolicy SocialInsurance { get; init; } = new();

    public IReadOnlyList<string> GetValidationErrors()
    {
        var errors = new List<string>();
        errors.AddRange(ProgressiveTaxSchedule.GetValidationErrors(TaxBrackets));

        if (SocialInsurance.Rate is < 0 or > 1)
        {
            errors.Add("Social insurance rate must be between 0 and 1.");
        }

        if (SocialInsurance.MonthlyCap is < 0)
        {
            errors.Add("Social insurance monthly cap cannot be negative.");
        }

        return errors;
    }
}

/// <summary>A tax band. <see cref="UpTo"/> is the inclusive upper limit; null means "no upper limit".</summary>
public sealed class TaxBracket
{
    public decimal? UpTo { get; init; }
    public decimal Rate { get; init; }
}

public sealed class SocialInsurancePolicy
{
    /// <summary>Fraction of base salary, e.g. 0.11 for 11%.</summary>
    public decimal Rate { get; init; }

    /// <summary>Maximum monthly contribution amount; null means uncapped.</summary>
    public decimal? MonthlyCap { get; init; }
}
