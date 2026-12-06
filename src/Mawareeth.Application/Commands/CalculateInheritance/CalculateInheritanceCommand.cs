using MediatR;

namespace Mawareeth.Application.Commands.CalculateInheritance;

public sealed record CalculateInheritanceCommand(Guid CaseId, Guid UserId) : IRequest;