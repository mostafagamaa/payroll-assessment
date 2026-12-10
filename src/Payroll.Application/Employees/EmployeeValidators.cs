using FluentValidation;
using Payroll.Application.Abstractions;

namespace Payroll.Application.Employees;

public sealed class EmployeeRequestValidator : AbstractValidator<EmployeeRequest>
{
    public const int FullNameMaxLength = 100;
    public const int TextMaxLength = 100;
    public const int EmailMaxLength = 254;

    public EmployeeRequestValidator(IClock clock)
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(FullNameMaxLength);
        RuleFor(x => x.Email).NotEmpty().MaximumLength(EmailMaxLength).EmailAddress();
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(TextMaxLength);
        RuleFor(x => x.Department).NotEmpty().MaximumLength(TextMaxLength);
        RuleFor(x => x.HireDate)
            .NotEmpty()
            .LessThanOrEqualTo(_ => clock.Today).WithMessage("Hire date cannot be in the future.");
        RuleFor(x => x.BaseMonthlySalary).GreaterThan(0);
        RuleFor(x => x.Status).IsInEnum();
        RuleForEach(x => x.Allowances).SetValidator(new PayItemValidator());
        RuleForEach(x => x.Deductions).SetValidator(new PayItemValidator());
    }
}

public sealed class PayItemValidator : AbstractValidator<PayItemDto>
{
    public const int NameMaxLength = 50;

    public PayItemValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(NameMaxLength);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}

public sealed class EmployeeSearchQueryValidator : AbstractValidator<EmployeeSearchQuery>
{
    public const int MaxPageSize = 100;

    public EmployeeSearchQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
        RuleFor(x => x.Status).IsInEnum();
    }
}
