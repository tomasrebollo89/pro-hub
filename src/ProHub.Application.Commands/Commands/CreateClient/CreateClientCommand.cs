using MediatR;

namespace ProHub.Application.Commands.Commands.CreateClient;

public record CreateClientCommand : IRequest<Guid>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Country { get; set; }
    public required string Province { get; set; }
    public required string City { get; set; }
}