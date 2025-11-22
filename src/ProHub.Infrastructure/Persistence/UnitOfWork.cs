using ProHub.Domain.Interfaces.Persistence;
using ProHub.Domain.Interfaces.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProHubDbContext _context;
    private readonly IUsersRepository _usersRepository;
    private readonly IProfessionalsRepository _professionalsRepository;
    private readonly IProfessionalSkillsRepository _professionalSkillsRepository;

    public UnitOfWork(
        ProHubDbContext context, 
        IUsersRepository usersRepository, 
        IProfessionalsRepository professionalsRepository, 
        IProfessionalSkillsRepository professionalSkillsRepository)
    {
        _context = context;
        _usersRepository = usersRepository;
        _professionalsRepository = professionalsRepository;
        _professionalSkillsRepository = professionalSkillsRepository;
    }

    public IUsersRepository UsersRepository => _usersRepository;

    public IProfessionalsRepository ProfessionalsRepository => _professionalsRepository;

    public IProfessionalSkillsRepository ProfessionalSkillsRepository => _professionalSkillsRepository;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}