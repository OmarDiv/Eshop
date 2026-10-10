namespace Identity.Domain.Models;

public class User : AggregateRoot<Guid>
{
    public string SubjectId { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string Status { get; private set; } = "Active";

    private readonly List<UserAddress> _addresses = [];
    public IReadOnlyList<UserAddress> Addresses => _addresses.AsReadOnly();

    private User() { } // EF Core

    public static User Create(Guid id, string subjectId, string email, string firstName, string lastName)
    {
        var user = new User
        {
            Id = id,
            SubjectId = subjectId,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };
        return user;
    }

    public void AddAddress(UserAddress address)
    {
        _addresses.Add(address);
    }
}
