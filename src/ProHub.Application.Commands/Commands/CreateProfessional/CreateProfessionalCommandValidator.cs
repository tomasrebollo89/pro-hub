using FluentValidation;
using ProHub.Domain.Interfaces.Validation;

namespace ProHub.Application.Commands.Commands.CreateProfessional;

public class CreateProfessionalCommandValidator : AbstractValidator<CreateProfessionalCommand>
{
    public CreateProfessionalCommandValidator(IEmailUniquenessChecker emailChecker)
    {
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.")
            .MustAsync(async (email, cancellationToken) => 
            {
                var exists = await emailChecker.IsEmailAlreadyInUse(email, cancellationToken);
                return !exists;
            })
            .WithMessage("This email address is already registered.");

        RuleFor(command => command.Password)
            .NotEmpty().WithMessage("Password is mandatory.")
            .MinimumLength(8).WithMessage("Password must have at least 8 characters.");

        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.")
            .Matches("^[a-zA-ZáéíóúÁÉÍÓÚñÑ\\s]+$").WithMessage("Name can only contain letters and spaces.");
            
        RuleFor(command => command.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.")
            .Matches("^[a-zA-ZáéíóúÁÉÍÓÚñÑ\\s]+$").WithMessage("Last name can only contain letters and spaces.");

        // === Rules for Phone Number ===
        
        RuleFor(command => command.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters.")
            .Matches("^[0-9\\s()-]+$").WithMessage("Phone number contains invalid characters.");
            // NOTE: For stricter formatting (e.g., +54 9 11...), use a more specific regex pattern.

        // === Rules for Location (Country, Province, City) ===
        
        RuleFor(command => command.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");
            
        RuleFor(command => command.Province)
            .NotEmpty().WithMessage("Province is required.")
            .MaximumLength(100).WithMessage("Province cannot exceed 100 characters.");
            
        RuleFor(command => command.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(command => command.AboutMe)
            .MaximumLength(500).WithMessage("The 'About Me' field cannot exceed 500 characters.");

        // === Skills Collection ===
        RuleFor(command => command.Skills)
            .NotNull().WithMessage("The skills list cannot be null.")
            .NotEmpty().WithMessage("You must specify at least one skill.")
            .Must(list => list.Count <= 15).WithMessage("You can register a maximum of 15 skills.");
        
        RuleForEach(command => command.Skills).SetValidator(new ProfessionalSkillDtoValidator());

        // === Social Media URLs (Optionals) ===
        
        RuleFor(command => command.InstagramUrl)
            .MaximumLength(255).WithMessage("Instagram URL cannot exceed 255 characters.")
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .When(command => !string.IsNullOrEmpty(command.InstagramUrl))
            .WithMessage("Instagram URL must be a valid absolute URL.");

        RuleFor(command => command.FacebookUrl)
            .MaximumLength(255).WithMessage("Facebook URL cannot exceed 255 characters.")
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .When(command => !string.IsNullOrEmpty(command.FacebookUrl))
            .WithMessage("Facebook URL must be a valid absolute URL.");

        RuleFor(command => command.TikTokUrl)
            .MaximumLength(255).WithMessage("TikTok URL cannot exceed 255 characters.")
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .When(command => !string.IsNullOrEmpty(command.TikTokUrl))
            .WithMessage("TikTok URL must be a valid absolute URL.");
    }
}