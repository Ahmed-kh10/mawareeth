namespace Mawareeth.Application.DTOs;

public sealed record InheritanceCaseDto(
    Guid Id,
    string Status,
    IReadOnlyCollection<HeirDto> Heirs);