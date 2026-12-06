using Mawareeth.Application.Commands.Login;
using Mawareeth.Application.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mawareeth.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    public sealed record AuthRequest(string Email, string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRequest request, CancellationToken ct)
    {
        var token = await _sender.Send(new RegisterCommand(request.Email, request.Password), ct);
        return Ok(new { token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request, CancellationToken ct)
    {
        var token = await _sender.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(new { token });
    }
}