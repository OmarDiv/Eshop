using Identity.Data;
using Identity.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.CQRS;
using Shared.Exceptions;

namespace Identity.Features.Profile;

public record UserProfileDto(Guid Id, string Email, string FirstName, string LastName);

public record GetProfileQuery(string SubjectId) : IQuery<UserProfileDto>;

public class GetProfileQueryHandler : IQueryHandler<GetProfileQuery, UserProfileDto>
{
    private readonly IdentityDbContext _dbContext;

    public GetProfileQueryHandler(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.SubjectId == request.SubjectId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(nameof(User), request.SubjectId);
        }

        return new UserProfileDto(user.Id, user.Email, user.FirstName, user.LastName);
    }
}
