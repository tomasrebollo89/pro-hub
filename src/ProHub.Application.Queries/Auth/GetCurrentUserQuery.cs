using MediatR;

namespace ProHub.Application.Queries.Auth;

public record GetCurrentUserQuery : IRequest<CurrentUserResult>
{
}

public record CurrentUserResult
{
    public required Guid UserId { get; init; }
    public required string Email { get; init; }
    public required string Name { get; init; }
    public required string LastName { get; init; }
    public required string Type { get; init; }
}