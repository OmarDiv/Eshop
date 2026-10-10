namespace Identity.Infrastructure.Keycloak.Models;

public class UserRepresentation
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public bool EmailVerified { get; set; } = true;
    public List<CredentialRepresentation> Credentials { get; set; } = [];
}
