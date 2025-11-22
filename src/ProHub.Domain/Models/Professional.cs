namespace ProHub.Domain.Models;

public class Professional
{
    public Guid Id { get; set; }
    public string AboutMe { get; set; }
    public string InstagramUrl { get; set; }
    public string FacebookUrl { get; set; }
    public string TikTokUrl { get; set; }
    public virtual ICollection<ProfessionalSkill> Skills { get; set; }
    public virtual User User { get; set; }
}