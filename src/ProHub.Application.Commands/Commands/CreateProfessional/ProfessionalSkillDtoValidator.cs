using FluentValidation;
using ProHub.Domain.Enums;

namespace ProHub.Application.Commands.Commands.CreateProfessional;

public class ProfessionalSkillDtoValidator : AbstractValidator<CreateProfessionalCommand.ProfessionalSkillDto>
{
    public ProfessionalSkillDtoValidator()
    {
        // === Skill ===
        RuleFor(x => x.Skill)
            .NotEmpty().WithMessage("Skill name is required.")
            .MaximumLength(50).WithMessage("Skill name cannot exceed 50 characters.")
            .Must(skillString => 
            {
                return Enum.TryParse<Skill>(skillString, ignoreCase: true, out _);
            })
            .WithMessage($"Skill must be one of the defined types: {string.Join(", ", Enum.GetNames(typeof(Skill)))}.");;

        // === Description ===
        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("Description cannot exceed 250 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description)); // Validation is optional if the property is nullable

        // === Since ===
        RuleFor(x => x.Since)
            .InclusiveBetween(1960, DateTime.UtcNow.Year)
            .WithMessage($"The 'Since' year must be a valid year between 1960 and {DateTime.UtcNow.Year}.");
    }
}