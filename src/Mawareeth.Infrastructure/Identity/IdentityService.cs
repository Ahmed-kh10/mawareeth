using Mawareeth.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Mawareeth.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Succeeded, string? UserId, IEnumerable<string> Errors)> RegisterAsync(string email, string password)
    {
        var user = new ApplicationUser { UserName = email, Email = email };
        var result = await _userManager.CreateAsync(user, password);

        return (result.Succeeded, user.Id, result.Errors.Select(e => e.Description));
    }

    public async Task<(bool Succeeded, string? UserId)> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
            return (false, null);

        var isValid = await _userManager.CheckPasswordAsync(user, password);
        return (isValid, isValid ? user.Id : null);
    }
}