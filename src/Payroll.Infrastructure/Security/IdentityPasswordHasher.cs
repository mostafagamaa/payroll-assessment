using Microsoft.AspNetCore.Identity;
using Payroll.Domain.Users;
using IPasswordHasher = Payroll.Application.Abstractions.IPasswordHasher;

namespace Payroll.Infrastructure.Security;

/// <summary>Adapter over ASP.NET Core Identity's PBKDF2 hasher (salted, versioned, iteration count managed by Microsoft).</summary>
internal sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string password) => _hasher.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
