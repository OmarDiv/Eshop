using FluentValidation;
using Identity.Infrastructure.Keycloak;
using MediatR;
using Shared.Contracts.CQRS;

namespace Identity.Features.Logout;

public record LogoutCommand(string RefreshToken) : ICommand<Unit>;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public class LogoutCommandHandler : ICommandHandler<LogoutCommand, Unit>
{
    private readonly IIdentityProviderService _identityProvider;

    public LogoutCommandHandler(IIdentityProviderService identityProvider)
    {
        _identityProvider = identityProvider;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await _identityProvider.LogoutAsync(request.RefreshToken, cancellationToken);
        return Unit.Value;
    }
}
