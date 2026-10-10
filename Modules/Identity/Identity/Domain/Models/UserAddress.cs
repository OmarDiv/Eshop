namespace Identity.Domain.Models;

public class UserAddress : Entity<Guid>
{
    public Guid UserId { get; private set; }
    public string Country { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public string Street { get; private set; } = default!;
    public string ZipCode { get; private set; } = default!;

    private UserAddress() { } // EF Core

    public static UserAddress Create(Guid id, Guid userId, string country, string city, string street, string zipCode)
    {
        return new UserAddress
        {
            Id = id,
            UserId = userId,
            Country = country,
            City = city,
            Street = street,
            ZipCode = zipCode,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };
    }
}
