namespace SegurosVida.Application.DTOs;

public class UsuarioLoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UsuarioResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}