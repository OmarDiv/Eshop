using FluentValidation;
using Identity.Infrastructure.Keycloak;
using Identity.Infrastructure.Keycloak.Models;
using MediatR;
using Shared.Contracts.CQRS;

namespace Identity.Features.Refresh;

public record RefreshCommand(string RefreshToken) : ICommand<TokenResponse>;

public class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class RefreshCommandHandler : ICommandHandler<RefreshCommand, TokenResponse>
{
    private readonly IIdentityProviderService _identityProvider;

    public RefreshCommandHandler(IIdentityProviderService identityProvider)
    {
        _identityProvider = identityProvider;
    }

    public async Task<TokenResponse> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        return await _identityProvider.RefreshTokenAsync(request.RefreshToken, cancellationToken);
    }
}
