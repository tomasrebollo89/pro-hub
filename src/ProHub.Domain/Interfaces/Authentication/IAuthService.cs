using ProHub.Domain.Models;

namespace ProHub.Domain.Interfaces.Authentication;

public interface IAuthService
{
    string HashPassword(User user, string password);
    bool VerifyPassword(User user, string hashedPassword, string providedPassword);
}