using MediatR;

namespace ProHub.Application.Queries.Auth;

public record LoginQuery : IRequest<LoginResult>
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}

public record LoginResult
{
    public required string Token { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public required Guid UserId { get; init; }
    public required string Email { get; init; }
    public required string Name { get; init; }
    public required string LastName { get; init; }
    public required string Type { get; init; }
}