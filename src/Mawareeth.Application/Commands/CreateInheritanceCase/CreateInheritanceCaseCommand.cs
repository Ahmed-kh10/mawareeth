using MediatR;

namespace Mawareeth.Application.Commands.CreateInheritanceCase;

public sealed record CreateInheritanceCaseCommand(Guid UserId) : IRequest<Guid>;