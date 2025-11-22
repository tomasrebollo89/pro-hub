using ProHub.Domain.Models;

namespace ProHub.Domain.Interfaces.Persistence.Repositories;

public interface IProfessionalsRepository
{
    Task<Professional> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Professional professional, CancellationToken cancellationToken);
    Task UpdateAsync(Professional professional, CancellationToken cancellationToken);
}