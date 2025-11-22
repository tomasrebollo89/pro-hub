using MediatR;
using Microsoft.Extensions.Logging;
using ProHub.Domain.Enums;
using ProHub.Domain.Interfaces.Authentication;
using ProHub.Domain.Interfaces.Persistence;
using ProHub.Domain.Models;

namespace ProHub.Application.Commands.Commands.CreateClient;

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService _authService;
    private readonly ILogger<CreateClientCommandHandler> _logger;

    public CreateClientCommandHandler(IUnitOfWork unitOfWork, IAuthService authService, ILogger<CreateClientCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _authService = authService;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateClientCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var user = new User
            {
                Email = command.Email,
                PasswordHash = string.Empty,
                AuthProvider = AuthProvider.Local,
                Type = UserType.Client,
                Name = command.Name,
                LastName = command.LastName,
                PhoneNumber = command.PhoneNumber,
                Country = command.Country,
                Province = command.Province,
                City = command.City,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _authService.HashPassword(user, command.Password);

            await _unitOfWork.UsersRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating a new client user.");
            throw;
        }
        
    }
}