namespace ProHub.Domain.Interfaces.Authentication;

public interface ITokenStore
{
    Task StoreTokenAsync(string token, Guid userId, DateTime expiresAt);
    Task<bool> IsTokenActiveAsync(string token);
    Task RevokeTokenAsync(string token);
}