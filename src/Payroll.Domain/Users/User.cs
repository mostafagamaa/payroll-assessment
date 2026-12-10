namespace Payroll.Domain.Users;

public sealed class User
{
    private User()
    {
    }

    public User(string username, string role, int? employeeId)
    {
        Username = username;
        Role = role;
        EmployeeId = employeeId;
    }

    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;

    /// <summary>Links an <see cref="Roles.Employee"/> account to the employee record it may view.</summary>
    public int? EmployeeId { get; private set; }

    public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;
}
