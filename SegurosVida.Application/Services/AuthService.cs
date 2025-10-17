using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using SegurosVida.Application.DTOs;
using SegurosVida.Application.Interfaces;
using SegurosVida.Domain.Entities;
using SegurosVida.Domain.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SegurosVida.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<UsuarioResponseDto> LoginAsync(UsuarioLoginDto loginDto)
    {
        _logger.LogInformation("Intento de login para usuario: {Username}", loginDto.Username);

        var usuario = await _usuarioRepository.GetByUsernameAsync(loginDto.Username);
        
        if (usuario == null)
        {
            _logger.LogWarning("Login fallido - Usuario no encontrado: {Username}", loginDto.Username);
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        if (usuario.PasswordHash != loginDto.Password)
        {
            _logger.LogWarning("Login fallido - Contraseña incorrecta para usuario: {Username}", loginDto.Username);
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var token = GenerateJwtToken(usuario);
        
        _logger.LogInformation("Login exitoso - Usuario: {Username}, Rol: {Rol}", usuario.Username, usuario.Rol);
        
        return new UsuarioResponseDto
        {
            Token = token,
            Rol = usuario.Rol,
            Username = usuario.Username
        };
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        _logger.LogDebug("Validando token JWT");
        // Implementación básica - en producción validar con el servidor
        return Task.FromResult(!string.IsNullOrEmpty(token));
    }

    private string GenerateJwtToken(Usuario usuario)
    {
        _logger.LogDebug("Generando token JWT para usuario: {Username}", usuario.Username);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.Role, usuario.Rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "SuperSecretKeyWithAtLeast32Characters!!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}