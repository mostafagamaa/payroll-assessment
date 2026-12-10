using FluentValidation;
using Payroll.Application.Abstractions;
using Payroll.Application.Common;
using Payroll.Domain.Employees;

namespace Payroll.Application.Employees;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken);
    Task<EmployeeDto> GetAsync(int id, CancellationToken cancellationToken);
    Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken);
    Task<EmployeeDto> UpdateAsync(int id, EmployeeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class EmployeeService(
    IEmployeeRepository employees,
    IUnitOfWork unitOfWork,
    IValidator<EmployeeRequest> requestValidator,
    IValidator<EmployeeSearchQuery> searchValidator) : IEmployeeService
{
    public async Task<PagedResult<EmployeeDto>> SearchAsync(EmployeeSearchQuery query, CancellationToken cancellationToken)
    {
        await searchValidator.ValidateAndThrowAsync(query, cancellationToken);
        var page = await employees.SearchAsync(query, cancellationToken);
        return page.Map(employee => employee.ToDto());
    }

    public async Task<EmployeeDto> GetAsync(int id, CancellationToken cancellationToken) =>
        (await GetExistingAsync(id, cancellationToken)).ToDto();

    public async Task<EmployeeDto> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureEmailIsUniqueAsync(request.Email, excludingEmployeeId: null, cancellationToken);

        var employee = new Employee(request.ToDetails(), request.Allowances.ToPayItems(), request.Deductions.ToPayItems());
        employees.Add(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.ToDto();
    }

    public async Task<EmployeeDto> UpdateAsync(int id, EmployeeRequest request, CancellationToken cancellationToken)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);
        var employee = await GetExistingAsync(id, cancellationToken);
        await EnsureEmailIsUniqueAsync(request.Email, id, cancellationToken);

        employee.Update(request.ToDetails(), request.Allowances.ToPayItems(), request.Deductions.ToPayItems());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var employee = await GetExistingAsync(id, cancellationToken);
        employee.MarkAsDeleted();
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Employee> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await employees.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Employee", id);

    private async Task EnsureEmailIsUniqueAsync(string email, int? excludingEmployeeId, CancellationToken cancellationToken)
    {
        var normalizedEmail = Employee.NormalizeEmail(email);
        if (await employees.EmailExistsAsync(normalizedEmail, excludingEmployeeId, cancellationToken))
        {
            throw new ConflictException($"An employee with email '{normalizedEmail}' already exists.");
        }
    }
}
