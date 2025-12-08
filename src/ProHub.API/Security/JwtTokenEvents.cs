using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProHub.Domain.Interfaces.Authentication;

namespace ProHub.API.Security;

public class JwtTokenEvents : JwtBearerEvents
{
    private readonly ILogger<JwtTokenEvents> _logger;
    private readonly ITokenStore _tokenStore;

    public JwtTokenEvents(ILogger<JwtTokenEvents> logger, ITokenStore tokenStore)
    {
        _logger = logger;
        _tokenStore = tokenStore;
    }

    public override async Task TokenValidated(TokenValidatedContext context)
    {
        try
        {
            if (_tokenStore == null)
            {
                _logger.LogWarning("No ITokenStore configured; skipping token revocation check.");
                return;
            }

            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            string token = null;

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }

            if (string.IsNullOrEmpty(token))
            {
                context.Fail("Missing token");
                return;
            }

            var isActive = await _tokenStore.IsTokenActiveAsync(token);
            if (!isActive)
            {
                context.Fail("Token is not active or has been revoked");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating token");
            context.Fail("Token validation error");
        }
    }
}