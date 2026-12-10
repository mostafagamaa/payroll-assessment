using Payroll.Application.Abstractions;
using Payroll.Infrastructure.Security;

namespace Payroll.Api.Security;

internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int? EmployeeId =>
        int.TryParse(httpContextAccessor.HttpContext?.User.FindFirst(PayrollClaimTypes.EmployeeId)?.Value, out var id)
            ? id
            : null;

    public bool IsInRole(string role) => httpContextAccessor.HttpContext?.User.IsInRole(role) ?? false;
}
