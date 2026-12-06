using Mawareeth.Application.DTOs;
using MediatR;

namespace Mawareeth.Application.Queries.GetInheritanceCaseById;

public sealed record GetInheritanceCaseByIdQuery(Guid CaseId, Guid UserId) : IRequest<InheritanceCaseDto?>;