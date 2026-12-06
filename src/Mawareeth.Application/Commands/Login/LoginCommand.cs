using MediatR;

namespace Mawareeth.Application.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<string>;