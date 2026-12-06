using Mawareeth.Application.Interfaces;
using MediatR;

namespace Mawareeth.Application.Commands.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, string>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<string> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.RegisterAsync(request.Email, request.Password);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors));

        return _tokenService.GenerateToken(result.UserId!, request.Email);
    }
}