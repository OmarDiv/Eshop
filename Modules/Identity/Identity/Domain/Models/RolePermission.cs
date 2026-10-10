namespace Identity.Domain.Models;

public class RolePermission
{
    public string RoleName { get; private set; } = default!;
    public int PermissionId { get; private set; }

    private RolePermission() { }

    public static RolePermission Create(string roleName, int permissionId)
    {
        return new RolePermission { RoleName = roleName, PermissionId = permissionId };
    }
}
