using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payroll.Application.Abstractions;
using Payroll.Domain.Employees;
using Payroll.Domain.Users;

namespace Payroll.Infrastructure.Persistence;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    /// <summary>Password given to the demo users. Comes from environment/user config, never from source.</summary>
    public string DemoPassword { get; init; } = string.Empty;
}

/// <summary>Applies pending migrations and inserts demo data into an empty database.</summary>
public sealed class DatabaseInitializer(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IOptions<SeedOptions> seedOptions,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var demoPassword = seedOptions.Value.DemoPassword;
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            logger.LogWarning("Seed:DemoPassword is not configured; skipping demo data.");
            return;
        }

        var employees = CreateDemoEmployees();
        dbContext.Employees.AddRange(employees);
        await dbContext.SaveChangesAsync(cancellationToken);

        AddUser("hr", Roles.Hr, employeeId: null);
        AddUser("sara", Roles.Employee, employees[0].Id);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {EmployeeCount} employees and demo users", employees.Count);

        void AddUser(string username, string role, int? employeeId)
        {
            var user = new User(username, role, employeeId);
            user.SetPasswordHash(passwordHasher.Hash(user, demoPassword));
            dbContext.Users.Add(user);
        }
    }

    private static List<Employee> CreateDemoEmployees() =>
    [
        Create("Sara Ali", "sara.ali@example.com", "Software Engineer", "Engineering", new DateOnly(2022, 3, 1), 18000m,
            [new PayItem("Transport", 1000m), new PayItem("Housing", 2500m)], [new PayItem("Loan repayment", 750m)]),
        Create("Omar Hassan", "omar.hassan@example.com", "HR Specialist", "Human Resources", new DateOnly(2021, 7, 15), 12000m,
            [new PayItem("Transport", 800m)], []),
        Create("Mona Adel", "mona.adel@example.com", "Accountant", "Finance", new DateOnly(2023, 1, 10), 5000m, [], []),
        Create("Youssef Kamal", "youssef.kamal@example.com", "QA Engineer", "Engineering", new DateOnly(2024, 9, 1), 9500m,
            [new PayItem("Transport", 600m)], []),
        Create("Nour Samir", "nour.samir@example.com", "Sales Executive", "Sales", new DateOnly(2020, 5, 20), 30000m,
            [new PayItem("Car", 3000m)], [], EmployeeStatus.Inactive)
    ];

    private static Employee Create(
        string name, string email, string jobTitle, string department, DateOnly hireDate, decimal salary,
        IEnumerable<PayItem> allowances, IEnumerable<PayItem> deductions, EmployeeStatus status = EmployeeStatus.Active) =>
        new(new EmployeeDetails(name, email, jobTitle, department, hireDate, salary, status), allowances, deductions);
}
