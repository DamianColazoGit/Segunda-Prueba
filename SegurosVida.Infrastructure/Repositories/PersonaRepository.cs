using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SegurosVida.Domain.Entities;
using SegurosVida.Domain.Interfaces;
using SegurosVida.Infrastructure.Data;

namespace SegurosVida.Infrastructure.Repositories;

public class PersonaRepository : IPersonaRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PersonaRepository> _logger;

    public PersonaRepository(ApplicationDbContext context, ILogger<PersonaRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Persona?> GetByIdAsync(int id)
    {
        _logger.LogDebug("Buscando persona por ID: {Id}", id);
        return await _context.Personas.FindAsync(id);
    }

    public async Task<Persona?> GetByIdentificacionAsync(string identificacion)
    {
        _logger.LogDebug("Buscando persona por identificación: {Identificacion}", identificacion);
        return await _context.Personas
            .FirstOrDefaultAsync(p => p.Identificacion == identificacion);
    }

    public async Task<IEnumerable<Persona>> GetAllAsync()
    {
        _logger.LogDebug("Obteniendo todas las personas");
        return await _context.Personas.ToListAsync();
    }

    public async Task<IEnumerable<Persona>> SearchAsync(string? nombre, bool? estado, int? edadMin, int? edadMax)
    {
        var query = _context.Personas.AsQueryable();

        if (!string.IsNullOrEmpty(nombre))
        {
            query = query.Where(p => p.NombreCompleto.Contains(nombre));
        }

        if (estado.HasValue)
        {
            query = query.Where(p => p.Estado == estado.Value);
        }

        if (edadMin.HasValue)
        {
            query = query.Where(p => p.Edad >= edadMin.Value);
        }

        if (edadMax.HasValue)
        {
            query = query.Where(p => p.Edad <= edadMax.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<Persona> AddAsync(Persona entity)
    {
        _context.Personas.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Persona entity)
    {
        _context.Personas.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Persona entity)
    {
        _context.Personas.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExisteIdentificacionAsync(string identificacion, int? excludeId = null)
    {
        var query = _context.Personas.Where(p => p.Identificacion == identificacion);
        
        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}