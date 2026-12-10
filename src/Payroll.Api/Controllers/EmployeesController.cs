using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Api.Security;
using Payroll.Application.Common;
using Payroll.Application.Employees;
using Payroll.Application.Payslips;

namespace Payroll.Api.Controllers;

[ApiController]
[Route("api/employees")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public sealed class EmployeesController(IEmployeeService employeeService, IPayslipService payslipService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AuthenticationSetup.HrOnlyPolicy)]
    [ProducesResponseType<PagedResult<EmployeeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<PagedResult<EmployeeDto>> Search([FromQuery] EmployeeSearchQuery query, CancellationToken cancellationToken) =>
        employeeService.SearchAsync(query, cancellationToken);

    [HttpGet("{id:int}")]
    [Authorize(Policy = AuthenticationSetup.HrOnlyPolicy)]
    [ProducesResponseType<EmployeeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<EmployeeDto> Get(int id, CancellationToken cancellationToken) =>
        employeeService.GetAsync(id, cancellationToken);

    [HttpPost]
    [Authorize(Policy = AuthenticationSetup.HrOnlyPolicy)]
    [ProducesResponseType<EmployeeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> Create(EmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await employeeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthenticationSetup.HrOnlyPolicy)]
    [ProducesResponseType<EmployeeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<EmployeeDto> Update(int id, EmployeeRequest request, CancellationToken cancellationToken) =>
        employeeService.UpdateAsync(id, request, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthenticationSetup.HrOnlyPolicy)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await employeeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>HR can view any payslip; an Employee only their own (enforced in the application layer).</summary>
    [HttpGet("{id:int}/payslip")]
    [ProducesResponseType<PayslipDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public Task<PayslipDto> GetPayslip(int id, [FromQuery] string? month, CancellationToken cancellationToken) =>
        payslipService.GetPayslipAsync(id, month, cancellationToken);
}
