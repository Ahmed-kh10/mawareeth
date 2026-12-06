namespace Mawareeth.Application.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, string? UserId, IEnumerable<string> Errors)> RegisterAsync(string email, string password);
    Task<(bool Succeeded, string? UserId)> ValidateCredentialsAsync(string email, string password);
}