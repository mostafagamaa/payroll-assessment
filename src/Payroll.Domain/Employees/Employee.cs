namespace Payroll.Domain.Employees;

public sealed class Employee
{
    private readonly List<PayItem> _allowances = [];
    private readonly List<PayItem> _deductions = [];

    private Employee()
    {
    }

    public Employee(EmployeeDetails details, IEnumerable<PayItem> allowances, IEnumerable<PayItem> deductions)
    {
        Update(details, allowances, deductions);
    }

    public int Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public DateOnly HireDate { get; private set; }
    public decimal BaseMonthlySalary { get; private set; }
    public EmployeeStatus Status { get; private set; }
    public bool IsDeleted { get; private set; }

    /// <summary>Fixed monthly amounts added to gross pay (e.g. transport, housing).</summary>
    public IReadOnlyCollection<PayItem> Allowances => _allowances.AsReadOnly();

    /// <summary>Fixed monthly amounts subtracted from pay (e.g. loan repayment).</summary>
    public IReadOnlyCollection<PayItem> Deductions => _deductions.AsReadOnly();

    public bool IsActive => Status == EmployeeStatus.Active;

    public void Update(EmployeeDetails details, IEnumerable<PayItem> allowances, IEnumerable<PayItem> deductions)
    {
        FullName = details.FullName.Trim();
        Email = NormalizeEmail(details.Email);
        JobTitle = details.JobTitle.Trim();
        Department = details.Department.Trim();
        HireDate = details.HireDate;
        BaseMonthlySalary = details.BaseMonthlySalary;
        Status = details.Status;

        _allowances.Clear();
        _allowances.AddRange(allowances);
        _deductions.Clear();
        _deductions.AddRange(deductions);
    }

    public void MarkAsDeleted() => IsDeleted = true;

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
