using MediatR;

namespace Mawareeth.Application.Commands.Register;

public sealed record RegisterCommand(string Email, string Password) : IRequest<string>;