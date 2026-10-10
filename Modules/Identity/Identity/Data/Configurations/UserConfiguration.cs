namespace Identity.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.SubjectId).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.SubjectId).IsUnique();

        builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
        builder.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LastName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(20);

        builder.HasMany(x => x.Addresses)
               .WithOne()
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        // Map private field
        builder.Metadata.FindNavigation(nameof(User.Addresses))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
