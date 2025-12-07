using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProHub.Application.Commands.Commands.CreateClient;
using ProHub.Application.Commands.Commands.CreateProfessional;
using ProHub.Application.Queries.Auth;
using ProHub.Domain.Interfaces.Authentication;

namespace ProHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITokenStore _tokenStore;

    public AuthController(IMediator mediator, ITokenStore tokenStore)
    {
        _mediator = mediator;
        _tokenStore = tokenStore;
    }

    [HttpPost("registerclient")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterClient([FromBody] CreateClientCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var newUserId = await _mediator.Send(command);

        return CreatedAtAction(nameof(RegisterClient), new { id = newUserId }, newUserId);
    }

    [HttpPost("registerprofessional")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterProfessional([FromBody] CreateProfessionalCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var newUserId = await _mediator.Send(command);

        return CreatedAtAction(nameof(RegisterProfessional), new { id = newUserId }, newUserId);
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginQuery request)
    {
        try
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return Unauthorized(new { error = "Invalid credentials" });
        }
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var result = await _mediator.Send(new GetCurrentUserQuery());
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    // Revoke the current token (user)
    [HttpPost("revoke")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeCurrentToken()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Unauthorized();

        var token = authHeader.Substring("Bearer ".Length).Trim();
        await _tokenStore.RevokeTokenAsync(token);
        return NoContent();
    }

    // Revoke a token by its value (admin)
    [HttpPost("revoke/{token}")]
    [Authorize] // optionally add role/policy for admin
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeTokenByValue([FromRoute] string token)
    {
        if (string.IsNullOrEmpty(token))
            return BadRequest();

        await _tokenStore.RevokeTokenAsync(token);
        return NoContent();
    }
}
