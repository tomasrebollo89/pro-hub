using Microsoft.AspNetCore.Identity;
using ProHub.Domain.Interfaces.Authentication;
using ProHub.Domain.Models;

namespace ProHub.Application.Commands.Services;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IPasswordHasher<User> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(User user, string hashedPassword, string providedPassword)
    {
        return _passwordHasher.VerifyHashedPassword(user, hashedPassword, providedPassword) != PasswordVerificationResult.Failed;
    }
}