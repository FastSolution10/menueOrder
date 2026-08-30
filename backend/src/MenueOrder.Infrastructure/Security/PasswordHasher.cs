using MenueOrder.Application.Common;
using MenueOrder.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MenueOrder.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.IPasswordHasher<StaffUser> _hasher = new PasswordHasher<StaffUser>();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string password, string hash) =>
        _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}
