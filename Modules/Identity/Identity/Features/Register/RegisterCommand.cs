using FluentValidation;
using Identity.Data;
using Identity.Domain.Models;
using Identity.Infrastructure.Keycloak;
using MediatR;
using Shared.Contracts.CQRS;
using Shared.Exceptions;

namespace Identity.Features.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Country,
    string City,
    string Street,
    string ZipCode) : ICommand<Guid>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.Country).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Street).NotEmpty();
    }
}

public class RegisterCommandHandler : ICommandHandler<RegisterCommand, Guid>
{
    private readonly IIdentityProviderService _identityProvider;
    private readonly IdentityDbContext _dbContext;

    public RegisterCommandHandler(IIdentityProviderService identityProvider, IdentityDbContext dbContext)
    {
        _identityProvider = identityProvider;
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
        {
            throw new BadRequestException("User already exists locally.");
        }

        // 1. Create in Keycloak
        var subjectId = await _identityProvider.RegisterUserAsync(request, cancellationToken);

        // 2. Create local User Aggregate
        var user = User.Create(Guid.NewGuid(), subjectId, request.Email, request.FirstName, request.LastName);
        
        var address = UserAddress.Create(Guid.NewGuid(), user.Id, request.Country, request.City, request.Street, request.ZipCode);
        user.AddAddress(address);

        try
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // Compensation: Delete user from Keycloak if local DB save fails
            await _identityProvider.DeleteUserAsync(subjectId, cancellationToken);
            throw;
        }

        return user.Id;
    }
}
