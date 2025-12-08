using System.Collections.Concurrent;
using ProHub.Domain.Interfaces.Authentication;

namespace ProHub.Infrastructure.Authentication;

public class InMemoryTokenStore : ITokenStore
{
    private readonly ConcurrentDictionary<string, DateTime> _store = new();

    public Task StoreTokenAsync(string token, Guid userId, DateTime expiresAt)
    {
        _store[token] = expiresAt;
        return Task.CompletedTask;
    }

    public Task<bool> IsTokenActiveAsync(string token)
    {
        if (_store.TryGetValue(token, out var expiresAt))
        {
            if (DateTime.UtcNow < expiresAt) return Task.FromResult(true);
            _store.TryRemove(token, out _);
        }
        return Task.FromResult(false);
    }

    public Task RevokeTokenAsync(string token)
    {
        _store.Remove(token, out _);
        return Task.CompletedTask;
    }
}