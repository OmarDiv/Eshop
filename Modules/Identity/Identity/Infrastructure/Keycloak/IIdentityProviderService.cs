using Identity.Features.Register;
using Identity.Infrastructure.Keycloak.Models;

namespace Identity.Infrastructure.Keycloak;

public interface IIdentityProviderService
{
    Task<string> RegisterUserAsync(RegisterCommand command, CancellationToken cancellationToken = default);
    Task DeleteUserAsync(string subjectId, CancellationToken cancellationToken = default);
    Task<TokenResponse> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
}
