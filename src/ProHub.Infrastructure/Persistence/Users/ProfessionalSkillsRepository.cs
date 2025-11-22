using ProHub.Domain.Interfaces.Persistence.Repositories;

public class ProfessionalSkillsRepository : IProfessionalSkillsRepository
{
    private readonly ProHubDbContext _context;

    public ProfessionalSkillsRepository(ProHubDbContext context)
    {
        _context = context;
    }
}