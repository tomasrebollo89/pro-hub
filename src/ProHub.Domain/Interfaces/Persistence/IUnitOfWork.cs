using ProHub.Domain.Interfaces.Persistence.Repositories;

namespace ProHub.Domain.Interfaces.Persistence;

public interface IUnitOfWork
{
    IUsersRepository UsersRepository { get; }
    IProfessionalsRepository ProfessionalsRepository { get; }
    IProfessionalSkillsRepository ProfessionalSkillsRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}