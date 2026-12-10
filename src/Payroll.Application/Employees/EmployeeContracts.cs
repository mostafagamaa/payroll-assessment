using Payroll.Domain.Employees;

namespace Payroll.Application.Employees;

public sealed record PayItemDto(string Name, decimal Amount);

/// <summary>Body for both create and update.</summary>
public sealed record EmployeeRequest(
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status,
    IReadOnlyList<PayItemDto>? Allowances,
    IReadOnlyList<PayItemDto>? Deductions);

public sealed record EmployeeDto(
    int Id,
    string FullName,
    string Email,
    string JobTitle,
    string Department,
    DateOnly HireDate,
    decimal BaseMonthlySalary,
    EmployeeStatus Status,
    IReadOnlyList<PayItemDto> Allowances,
    IReadOnlyList<PayItemDto> Deductions);

public sealed record EmployeeSearchQuery(
    string? Search = null,
    string? Department = null,
    EmployeeStatus? Status = null,
    int Page = 1,
    int PageSize = 10);

internal static class EmployeeMappings
{
    public static EmployeeDto ToDto(this Employee employee) => new(
        employee.Id,
        employee.FullName,
        employee.Email,
        employee.JobTitle,
        employee.Department,
        employee.HireDate,
        employee.BaseMonthlySalary,
        employee.Status,
        employee.Allowances.Select(ToDto).ToList(),
        employee.Deductions.Select(ToDto).ToList());

    public static EmployeeDetails ToDetails(this EmployeeRequest request) => new(
        request.FullName,
        request.Email,
        request.JobTitle,
        request.Department,
        request.HireDate,
        request.BaseMonthlySalary,
        request.Status);

    public static IEnumerable<PayItem> ToPayItems(this IReadOnlyList<PayItemDto>? items) =>
        (items ?? []).Select(item => new PayItem(item.Name.Trim(), item.Amount));

    private static PayItemDto ToDto(PayItem item) => new(item.Name, item.Amount);
}
