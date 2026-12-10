namespace Payroll.Domain.Common;

/// <summary>Raised when a request is well-formed but breaks a business rule (mapped to HTTP 422).</summary>
public sealed class BusinessRuleViolationException(string message) : Exception(message);
