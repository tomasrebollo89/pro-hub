using MediatR;

namespace ProHub.Application.Commands.Commands.CreateProfessional;

public record CreateProfessionalCommand : IRequest<Guid>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Country { get; set; }
    public required string Province { get; set; }
    public required string City { get; set; }
    public string AboutMe { get; set; }
    public string InstagramUrl { get; set; }
    public string FacebookUrl { get; set; }
    public string TikTokUrl { get; set; }
    public required List<ProfessionalSkillDto> Skills { get; set; }

    public record ProfessionalSkillDto
    {
        public required string Skill { get; set; }
        public required string Description { get; set; }
        public int Since { get; set; }
    }
}