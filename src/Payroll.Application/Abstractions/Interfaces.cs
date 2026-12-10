using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Domain.Employees;
using Payroll.Domain.Users;

namespace Payroll.Application.Abstractions;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PagedResult<Employee>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string normalizedEmail, int? excludingEmployeeId, CancellationToken cancellationToken);
    void Add(Employee employee);
}

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IClock
{
    DateTimeOffset UtcNow { get; }
    DateOnly Today { get; }
}

/// <summary>The authenticated caller, independent of HTTP.</summary>
public interface ICurrentUser
{
    int? EmployeeId { get; }
    bool IsInRole(string role);
}

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}

public interface IAccessTokenIssuer
{
    AccessToken Issue(User user);
}

public sealed record AccessToken(string Token, DateTimeOffset ExpiresAt);
