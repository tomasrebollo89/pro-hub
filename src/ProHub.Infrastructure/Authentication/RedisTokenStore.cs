using StackExchange.Redis;
using ProHub.Domain.Interfaces.Authentication;

namespace ProHub.Infrastructure.Authentication;

public class RedisTokenStore : ITokenStore
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _db;
    private const string TokenKeyPrefix = "token:";

    public RedisTokenStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = _redis.GetDatabase();
    }

    public async Task StoreTokenAsync(string token, Guid userId, DateTime expiresAt)
    {
        var key = TokenKeyPrefix + token;
        var ttl = expiresAt.ToUniversalTime() - DateTime.UtcNow;
        await _db.StringSetAsync(key, userId.ToString(), ttl);
    }

    public async Task<bool> IsTokenActiveAsync(string token)
    {
        var key = TokenKeyPrefix + token;
        return await _db.KeyExistsAsync(key);
    }

    public async Task RevokeTokenAsync(string token)
    {
        var key = TokenKeyPrefix + token;
        await _db.KeyDeleteAsync(key);
    }
}