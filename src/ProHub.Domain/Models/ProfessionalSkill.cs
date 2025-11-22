using ProHub.Domain.Enums;

namespace ProHub.Domain.Models;

public class ProfessionalSkill
{
    public Guid Id { get; set; }
    public Guid ProfessionalId { get; set; }
    public Skill Skill { get; set; }
    public string Description { get; set; }
    public int Since { get; set; }
    public virtual Professional Professional { get; set; }
}