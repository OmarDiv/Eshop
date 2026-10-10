namespace Identity.Domain.Models;

public class Permission
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;

    private Permission() { }

    public static Permission Create(int id, string name)
    {
        return new Permission { Id = id, Name = name };
    }
}
