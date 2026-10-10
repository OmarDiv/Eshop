using FluentValidation;
using Identity.Infrastructure.Keycloak;
using Identity.Infrastructure.Keycloak.Models;
using MediatR;
using Shared.Contracts.CQRS;

namespace Identity.Features.Login;

public record LoginCommand(string Email, string Password) : ICommand<TokenResponse>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler : ICommandHandler<LoginCommand, TokenResponse>
{
    private readonly IIdentityProviderService _identityProvider;

    public LoginCommandHandler(IIdentityProviderService identityProvider)
    {
        _identityProvider = identityProvider;
    }

    public async Task<TokenResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await _identityProvider.LoginAsync(request.Email, request.Password, cancellationToken);
    }
}
