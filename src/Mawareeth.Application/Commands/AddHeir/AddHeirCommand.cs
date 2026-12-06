using MediatR;

namespace Mawareeth.Application.Commands.AddHeir;

public sealed record AddHeirCommand(Guid CaseId, string HeirType, int Count, Guid UserId) : IRequest;