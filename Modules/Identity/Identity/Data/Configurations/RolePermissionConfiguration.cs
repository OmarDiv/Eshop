namespace Identity.Data.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(x => new { x.RoleName, x.PermissionId });
        
        builder.Property(x => x.RoleName).IsRequired().HasMaxLength(50);
        
        builder.HasOne<Permission>()
               .WithMany()
               .HasForeignKey(x => x.PermissionId)
               .OnDelete(DeleteBehavior.Cascade);

        // Admin has all permissions, Customer has read permissions + Basket/Ordering write
        builder.HasData(
            // Admin
            RolePermission.Create("Admin", 1),
            RolePermission.Create("Admin", 2),
            RolePermission.Create("Admin", 3),
            RolePermission.Create("Admin", 4),
            RolePermission.Create("Admin", 5),
            RolePermission.Create("Admin", 6),
            
            // Customer
            RolePermission.Create("Customer", 1), // Catalog:Read
            RolePermission.Create("Customer", 3), // Basket:Read
            RolePermission.Create("Customer", 4), // Basket:Write
            RolePermission.Create("Customer", 5), // Ordering:Read
            RolePermission.Create("Customer", 6)  // Ordering:Write
        );
    }
}
