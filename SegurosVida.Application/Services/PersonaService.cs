using Microsoft.Extensions.Logging;
using SegurosVida.Application.DTOs;
using SegurosVida.Application.Interfaces;
using SegurosVida.Domain.Entities;
using SegurosVida.Domain.Interfaces;
using SegurosVida.Domain.ValueObjects;

namespace SegurosVida.Application.Services;

public class PersonaService : IPersonaService
{
    private readonly IPersonaRepository _personaRepository;
    private readonly ILogger<PersonaService> _logger;

    public PersonaService(IPersonaRepository personaRepository, ILogger<PersonaService> logger)
    {
        _personaRepository = personaRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<PersonaDto>> GetAllPersonasAsync()
    {
        _logger.LogInformation("Obteniendo todas las personas");
        
        var personas = await _personaRepository.GetAllAsync();
        
        _logger.LogInformation("Se obtuvieron {Count} personas", personas.Count());
        return personas.Select(MapToDto);
    }

    public async Task<PersonaDto?> GetPersonaByIdAsync(int id)
    {
        _logger.LogInformation("Buscando persona con ID: {PersonaId}", id);
        
        var persona = await _personaRepository.GetByIdAsync(id);
        
        if (persona == null)
        {
            _logger.LogWarning("Persona con ID {PersonaId} no encontrada", id);
            return null;
        }

        _logger.LogInformation("Persona con ID {PersonaId} encontrada: {Nombre}", id, persona.NombreCompleto);
        return MapToDto(persona);
    }

    public async Task<PersonaDto> CreatePersonaAsync(CreatePersonaDto createPersonaDto)
    {
        _logger.LogInformation("Creando nueva persona: {Nombre}", createPersonaDto.NombreCompleto);

        // Validar identificación única
        if (await _personaRepository.ExisteIdentificacionAsync(createPersonaDto.Identificacion))
        {
            _logger.LogWarning("Intento de crear persona con identificación duplicada: {Identificacion}", createPersonaDto.Identificacion);
            throw new InvalidOperationException("La identificación ya existe");
        }

        var persona = new Persona(
            createPersonaDto.NombreCompleto,
            createPersonaDto.Identificacion,
            createPersonaDto.Edad,
            createPersonaDto.Genero,
            createPersonaDto.Estado
        );

        persona.ActualizarAtributos(createPersonaDto.AtributosAdicionales);

        var createdPersona = await _personaRepository.AddAsync(persona);
        
        _logger.LogInformation("Persona creada exitosamente - ID: {Id}, Nombre: {Nombre}", createdPersona.Id, createdPersona.NombreCompleto);
        return MapToDto(createdPersona);
    }

    public async Task<PersonaDto?> UpdatePersonaAsync(int id, UpdatePersonaDto updatePersonaDto)
    {
        _logger.LogInformation("Actualizando persona con ID: {PersonaId}", id);

        var persona = await _personaRepository.GetByIdAsync(id);
        if (persona == null)
        {
            _logger.LogWarning("Persona con ID {PersonaId} no encontrada para actualizar", id);
            return null;
        }

        // Validar identificación única excluyendo el actual
        if (await _personaRepository.ExisteIdentificacionAsync(updatePersonaDto.Identificacion, id))
        {
            _logger.LogWarning("Intento de actualizar persona con identificación duplicada: {Identificacion}", updatePersonaDto.Identificacion);
            throw new InvalidOperationException("La identificación ya existe");
        }

        persona.Actualizar(
            updatePersonaDto.NombreCompleto,
            updatePersonaDto.Identificacion,
            updatePersonaDto.Edad,
            updatePersonaDto.Genero,
            updatePersonaDto.Estado
        );

        persona.ActualizarAtributos(updatePersonaDto.AtributosAdicionales);

        await _personaRepository.UpdateAsync(persona);
        
        _logger.LogInformation("Persona actualizada exitosamente - ID: {Id}, Nombre: {Nombre}", persona.Id, persona.NombreCompleto);
        return MapToDto(persona);
    }

    public async Task<bool> DeletePersonaAsync(int id)
    {
        _logger.LogInformation("Eliminando persona con ID: {PersonaId}", id);

        var persona = await _personaRepository.GetByIdAsync(id);
        if (persona == null)
        {
            _logger.LogWarning("Persona con ID {PersonaId} no encontrada para eliminar", id);
            return false;
        }

        await _personaRepository.DeleteAsync(persona);
        
        _logger.LogInformation("Persona eliminada exitosamente - ID: {Id}, Nombre: {Nombre}", persona.Id, persona.NombreCompleto);
        return true;
    }

    public async Task<IEnumerable<PersonaDto>> SearchPersonasAsync(string? nombre, bool? estado, int? edadMin, int? edadMax)
    {
        _logger.LogInformation("Buscando personas - Nombre: {Nombre}, Estado: {Estado}, EdadMin: {EdadMin}, EdadMax: {EdadMax}", 
            nombre, estado, edadMin, edadMax);

        var personas = await _personaRepository.SearchAsync(nombre, estado, edadMin, edadMax);
        
        _logger.LogInformation("Búsqueda completada - Se encontraron {Count} personas", personas.Count());
        return personas.Select(MapToDto);
    }

    private static PersonaDto MapToDto(Persona persona)
    {
        return new PersonaDto
        {
            Id = persona.Id,
            NombreCompleto = persona.NombreCompleto,
            Identificacion = persona.Identificacion,
            Edad = persona.Edad,
            Genero = persona.Genero,
            Estado = persona.Estado,
            AtributosAdicionales = persona.AtributosAdicionales
        };
    }
}