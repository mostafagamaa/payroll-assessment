using System.Reflection;
using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;

namespace Payroll.UnitTests;

internal sealed class FixedClock(DateOnly today) : IClock
{
    public DateTimeOffset UtcNow => new(today.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
    public DateOnly Today => today;
}

internal sealed class FakeCurrentUser(string role, int? employeeId = null) : ICurrentUser
{
    public int? EmployeeId => employeeId;
    public bool IsInRole(string requestedRole) => requestedRole == role;
}

/// <summary>In-memory repository so application services are tested without a database.</summary>
internal sealed class InMemoryEmployeeRepository : IEmployeeRepository, IUnitOfWork
{
    private readonly List<Employee> _employees = [];
    private int _nextId = 1;

    public int SaveCount { get; private set; }

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_employees.FirstOrDefault(e => e.Id == id && !e.IsDeleted));

    public Task<PagedResult<Employee>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken)
    {
        var active = _employees.Where(e => !e.IsDeleted).ToList();
        var items = active.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList();
        return Task.FromResult(new PagedResult<Employee>(items, query.Page, query.PageSize, active.Count));
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, int? excludingEmployeeId, CancellationToken cancellationToken) =>
        Task.FromResult(_employees.Any(e => !e.IsDeleted && e.Email == normalizedEmail && e.Id != excludingEmployeeId));

    public void Add(Employee employee)
    {
        typeof(Employee).GetProperty(nameof(Employee.Id))!.SetValue(employee, _nextId++, BindingFlags.NonPublic, null, null, null);
        _employees.Add(employee);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}

internal static class EmployeeFactory
{
    public static Employee Create(
        decimal baseSalary = 10000m,
        EmployeeStatus status = EmployeeStatus.Active,
        DateOnly? hireDate = null,
        IEnumerable<PayItem>? allowances = null,
        IEnumerable<PayItem>? deductions = null) =>
        new(
            new EmployeeDetails("Test Employee", "test@example.com", "Engineer", "Engineering",
                hireDate ?? new DateOnly(2024, 1, 1), baseSalary, status),
            allowances ?? [],
            deductions ?? []);

    public static EmployeeRequest ValidRequest(string email = "new.person@example.com") => new(
        "New Person", email, "Developer", "Engineering", new DateOnly(2025, 1, 15), 12000m, EmployeeStatus.Active,
        [new PayItemDto("Transport", 500m)], []);
}
