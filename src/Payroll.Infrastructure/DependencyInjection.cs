using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Payroll.Application.Abstractions;
using Payroll.Domain.Payroll;
using Payroll.Infrastructure.Persistence;
using Payroll.Infrastructure.Security;

namespace Payroll.Infrastructure;

public static class DependencyInjection
{
    public const string PayrollSectionName = "Payroll";
    private const string ConnectionStringName = "PayrollDb";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString, sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<DatabaseInitializer>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.SigningKey.Length >= JwtOptions.MinimumKeyLength,
                $"Jwt:SigningKey must be at least {JwtOptions.MinimumKeyLength} characters.")
            .ValidateOnStart();
        services.AddOptions<SeedOptions>().Bind(configuration.GetSection(SeedOptions.SectionName));

        return services.AddPayrollRules(configuration);
    }

    /// <summary>Registers the deduction strategies in payslip order; add a new rule here to extend payroll.</summary>
    private static IServiceCollection AddPayrollRules(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PayrollPolicy>()
            .Bind(configuration.GetSection(PayrollSectionName))
            .Validate(policy => policy.GetValidationErrors().Count == 0, "Payroll configuration is invalid.")
            .ValidateOnStart();

        services.AddSingleton(provider => provider.GetRequiredService<IOptions<PayrollPolicy>>().Value);
        services.AddSingleton(provider => new ProgressiveTaxSchedule(provider.GetRequiredService<PayrollPolicy>().TaxBrackets));
        services.AddSingleton<IDeductionRule>(provider => new SocialInsuranceRule(provider.GetRequiredService<PayrollPolicy>().SocialInsurance));
        services.AddSingleton<IDeductionRule, IncomeTaxRule>();
        services.AddSingleton<IDeductionRule, EmployeeDeductionsRule>();
        services.AddSingleton<IPayrollCalculator, PayrollCalculator>();

        return services;
    }
}
