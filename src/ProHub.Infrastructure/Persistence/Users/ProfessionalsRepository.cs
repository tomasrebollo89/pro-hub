using ProHub.Domain.Interfaces.Persistence.Repositories;
using ProHub.Domain.Models;

namespace ProHub.Infrastructure.Persistence.Users;

public class ProfessionalsRepository : IProfessionalsRepository
{
    private readonly ProHubDbContext _context;

    public ProfessionalsRepository(ProHubDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Professional professional, CancellationToken cancellationToken)
    {
        await _context.Professionals.AddAsync(professional, cancellationToken);
    }

    public async Task<Professional> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Professionals.FindAsync([id], cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Professional professional, CancellationToken cancellationToken)
    {
        _context.Professionals.Update(professional);
        await _context.SaveChangesAsync(cancellationToken);
    }
}