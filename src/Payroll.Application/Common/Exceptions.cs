namespace Payroll.Application.Common;

public sealed class NotFoundException(string resource, object key)
    : Exception($"{resource} with id '{key}' was not found.");

public sealed class ConflictException(string message) : Exception(message);

public sealed class ForbiddenAccessException(string message) : Exception(message);

public sealed class AuthenticationFailedException() : Exception("Invalid username or password.");
