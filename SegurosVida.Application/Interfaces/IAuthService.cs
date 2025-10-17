using SegurosVida.Application.DTOs;

namespace SegurosVida.Application.Interfaces;

public interface IAuthService
{
    Task<UsuarioResponseDto> LoginAsync(UsuarioLoginDto loginDto);
    Task<bool> ValidateTokenAsync(string token);
}