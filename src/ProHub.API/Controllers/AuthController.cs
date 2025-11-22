using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProHub.Application.Commands.Commands.CreateClient;
using ProHub.Application.Commands.Commands.CreateProfessional;

namespace ProHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("registerclient")] // Endpoint: POST /api/auth/register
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

    [HttpPost("registerprofessional")] // Endpoint: POST /api/auth/register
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
}
