using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProHub.Domain.Interfaces.Authentication;
using ProHub.Domain.Interfaces.Persistence;

namespace ProHub.Application.Queries.Auth;

public class LoginQueryHandler : IRequestHandler<LoginQuery, LoginResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenStore _tokenStore;
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public LoginQueryHandler(
        IUnitOfWork unitOfWork,
        IAuthService authService,
        IConfiguration configuration,
        ITokenStore tokenStore)
    {
        _unitOfWork = unitOfWork;
        _authService = authService;
        _configuration = configuration;
        _tokenStore = tokenStore;
    }

    public async Task<LoginResult> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.UsersRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException("Invalid credentials");

        var verified = _authService.VerifyPassword(user, user.PasswordHash, request.Password);
        if (!verified)
            throw new KeyNotFoundException("Invalid credentials");

        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key not configured");
        var issuer = jwtSection["Issuer"] ?? "ProHub";
        var audience = jwtSection["Audience"] ?? "ProHubClients";
        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var m) ? m : 60;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // <- add explicit NameIdentifier
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Email, user.Email), // optional but helpful
            new Claim("name", user.Name ?? string.Empty),
            new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}"), // optional
            new Claim("type", user.Type.ToString())
        };

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        // persist token during validity time (in-memory)
        await _tokenStore.StoreTokenAsync(tokenString, user.Id, expiresAt);

        return new LoginResult
        {
            Token = tokenString,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email,
            Name = user.Name,
            LastName = user.LastName,
            Type = user.Type.ToString()
        };
    }
}