using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Mawareeth.Application.Commands.AddHeir;
using Mawareeth.Application.Commands.CalculateInheritance;
using Mawareeth.Application.Commands.CreateInheritanceCase;
using Mawareeth.Application.Queries.GetInheritanceCaseById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Mawareeth.API.Controllers;

[ApiController]
[Route("api/inheritance-cases")]
[Authorize]
public sealed class InheritanceCasesController : ControllerBase
{
    private readonly ISender _sender;

    public InheritanceCasesController(ISender sender)
    {
        _sender = sender;
    }

    public sealed record AddHeirRequest(string HeirType, int Count);

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    [HttpPost]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var caseId = await _sender.Send(new CreateInheritanceCaseCommand(CurrentUserId), ct);
        return CreatedAtAction(nameof(GetById), new { id = caseId }, new { id = caseId });
    }

    [HttpPost("{id:guid}/heirs")]
    public async Task<IActionResult> AddHeir(Guid id, [FromBody] AddHeirRequest request, CancellationToken ct)
    {
        await _sender.Send(new AddHeirCommand(id, request.HeirType, request.Count, CurrentUserId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/calculate")]
    public async Task<IActionResult> Calculate(Guid id, CancellationToken ct)
    {
        await _sender.Send(new CalculateInheritanceCommand(id, CurrentUserId), ct);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _sender.Send(new GetInheritanceCaseByIdQuery(id, CurrentUserId), ct);
        return result is null ? NotFound() : Ok(result);
    }
}