namespace SegurosVida.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;

    public Usuario() { }

    public Usuario(string username, string passwordHash, string rol)
    {
        Username = username;
        PasswordHash = passwordHash;
        Rol = rol;
    }
}