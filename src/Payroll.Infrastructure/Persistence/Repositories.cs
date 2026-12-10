using Microsoft.EntityFrameworkCore;
using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;
using Payroll.Domain.Users;

namespace Payroll.Infrastructure.Persistence;

internal sealed class EmployeeRepository(AppDbContext dbContext) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Employees.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<PagedResult<Employee>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken)
    {
        var employees = dbContext.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            employees = employees.Where(e => e.FullName.Contains(term) || e.Email.Contains(term) || e.JobTitle.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Department))
        {
            employees = employees.Where(e => e.Department == query.Department.Trim());
        }

        if (query.Status is { } status)
        {
            employees = employees.Where(e => e.Status == status);
        }

        var totalCount = await employees.CountAsync(cancellationToken);
        var items = await employees
            .OrderBy(e => e.FullName)
            .ThenBy(e => e.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Employee>(items, query.Page, query.PageSize, totalCount);
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, int? excludingEmployeeId, CancellationToken cancellationToken) =>
        dbContext.Employees.AnyAsync(
            e => e.Email == normalizedEmail && (excludingEmployeeId == null || e.Id != excludingEmployeeId),
            cancellationToken);

    public void Add(Employee employee) => dbContext.Employees.Add(employee);
}

internal sealed class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
}
