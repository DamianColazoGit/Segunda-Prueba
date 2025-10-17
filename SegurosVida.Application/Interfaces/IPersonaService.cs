using SegurosVida.Application.DTOs;

namespace SegurosVida.Application.Interfaces;

public interface IPersonaService
{
    Task<IEnumerable<PersonaDto>> GetAllPersonasAsync();
    Task<PersonaDto?> GetPersonaByIdAsync(int id);
    Task<PersonaDto> CreatePersonaAsync(CreatePersonaDto createPersonaDto);
    Task<PersonaDto?> UpdatePersonaAsync(int id, UpdatePersonaDto updatePersonaDto);
    Task<bool> DeletePersonaAsync(int id);
    Task<IEnumerable<PersonaDto>> SearchPersonasAsync(string? nombre, bool? estado, int? edadMin, int? edadMax);
}