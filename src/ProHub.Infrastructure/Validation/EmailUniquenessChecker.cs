using Microsoft.EntityFrameworkCore;
using ProHub.Domain.Interfaces.Validation;

namespace ProHub.Infrastructure.Validation;

public class EmailUniquenessChecker : IEmailUniquenessChecker
{
    private readonly ProHubDbContext _context;

    public EmailUniquenessChecker(ProHubDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsEmailAlreadyInUse(string email, CancellationToken cancellationToken)
    {
        return await _context.Users
                             .AsNoTracking()
                             .AnyAsync(u => u.Email == email, cancellationToken);
    }
}