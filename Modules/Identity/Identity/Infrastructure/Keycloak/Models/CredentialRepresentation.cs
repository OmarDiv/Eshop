namespace Identity.Infrastructure.Keycloak.Models;

public class CredentialRepresentation
{
    public string Type { get; set; } = "password";
    public string Value { get; set; } = string.Empty;
    public bool Temporary { get; set; } = false;
}
