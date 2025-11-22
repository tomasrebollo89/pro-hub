using MediatR;
using Microsoft.Extensions.Logging;
using ProHub.Domain.Enums;
using ProHub.Domain.Interfaces.Authentication;
using ProHub.Domain.Interfaces.Persistence;
using ProHub.Domain.Models;

namespace ProHub.Application.Commands.Commands.CreateProfessional;

public class CreateProfessionalCommandHandler : IRequestHandler<CreateProfessionalCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService _authService;
    private readonly ILogger<CreateProfessionalCommandHandler> _logger;

    public CreateProfessionalCommandHandler(
        IUnitOfWork unitOfWork, 
        IAuthService authService, 
        ILogger<CreateProfessionalCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _authService = authService;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateProfessionalCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var user = new User
            {
                Email = command.Email,
                PasswordHash = string.Empty,
                AuthProvider = AuthProvider.Local,
                Type = UserType.Professional,
                Name = command.Name,
                LastName = command.LastName,
                PhoneNumber = command.PhoneNumber,
                Country = command.Country,
                Province = command.Province,
                City = command.City,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var professional = new Professional
            {
                User = user,
                AboutMe = command.AboutMe,
                InstagramUrl = command.InstagramUrl,
                FacebookUrl = command.FacebookUrl,
                TikTokUrl = command.TikTokUrl,
                Skills = command.Skills.Select(skill => new ProfessionalSkill
                {
                    Skill = Enum.TryParse<Skill>(skill.Skill, out var parsedSkill) ? parsedSkill : Skill.Undefined,
                    Description = skill.Description,
                    Since = skill.Since
                }).ToList()
            };

            user.PasswordHash = _authService.HashPassword(user, command.Password);

            await _unitOfWork.UsersRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.ProfessionalsRepository.AddAsync(professional, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return professional.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating a new professional user.");
            throw;
        }
    }
}