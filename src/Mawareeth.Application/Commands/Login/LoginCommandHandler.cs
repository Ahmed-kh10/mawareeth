using Mawareeth.Application.Interfaces;
using MediatR;

namespace Mawareeth.Application.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, string>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.ValidateCredentialsAsync(request.Email, request.Password);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException("بيانات الدخول غير صحيحة.");

        return _tokenService.GenerateToken(result.UserId!, request.Email);
    }
}