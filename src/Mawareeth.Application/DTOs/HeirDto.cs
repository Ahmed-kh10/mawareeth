namespace Mawareeth.Application.DTOs;

public sealed record HeirDto(
    string Type,
    int Count,
    string Share,
    bool IsBlocked);