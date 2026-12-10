using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Payroll.Application.Auth;
using Payroll.Application.Employees;
using Payroll.Application.Payslips;

namespace Payroll.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Singleton);
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IPayslipService, PayslipService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
