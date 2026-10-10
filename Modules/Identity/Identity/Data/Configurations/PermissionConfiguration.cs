namespace Identity.Data.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever(); // We provide the IDs explicitly
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

        builder.HasData(
            Permission.Create(1, "Catalog:Read"),
            Permission.Create(2, "Catalog:Write"),
            Permission.Create(3, "Basket:Read"),
            Permission.Create(4, "Basket:Write"),
            Permission.Create(5, "Ordering:Read"),
            Permission.Create(6, "Ordering:Write")
        );
    }
}
