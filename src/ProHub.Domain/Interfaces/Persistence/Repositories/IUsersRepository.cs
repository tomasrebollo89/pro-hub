using ProHub.Domain.Models;

namespace ProHub.Domain.Interfaces.Persistence.Repositories;

public interface IUsersRepository
{
    Task<User> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(User user, CancellationToken cancellationToken);
    Task UpdateAsync(User user, CancellationToken cancellationToken);
}