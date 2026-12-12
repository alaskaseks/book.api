using Microsoft.AspNetCore.Identity;
using BookingApi.Application.Services.Hash;
using BookingApi.Domain.Entity;

namespace BookingApi.Infrastructure.Services.Hash;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(new User(), password);
    }

    public bool Verify(string hash, string password)
    {
        return _hasher.VerifyHashedPassword(new User(), hash, password) != PasswordVerificationResult.Failed;
    }
}
