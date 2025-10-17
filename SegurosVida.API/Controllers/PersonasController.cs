using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SegurosVida.Application.DTOs;
using SegurosVida.Application.Interfaces;

namespace SegurosVida.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PersonasController : ControllerBase
{
    private readonly IPersonaService _personaService;
    private readonly ILogger<PersonasController> _logger;

    public PersonasController(IPersonaService personaService, ILogger<PersonasController> logger)
    {
        _personaService = personaService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonaDto>>> GetPersonas()
    {
        _logger.LogInformation("Solicitud para obtener todas las personas");
        var personas = await _personaService.GetAllPersonasAsync();
        return Ok(personas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonaDto>> GetPersona(int id)
    {
        var persona = await _personaService.GetPersonaByIdAsync(id);
        if (persona == null) return NotFound();
        return Ok(persona);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PersonaDto>> CreatePersona(CreatePersonaDto createPersonaDto)
    {
        try
        {
            var persona = await _personaService.CreatePersonaAsync(createPersonaDto);
            return CreatedAtAction(nameof(GetPersona), new { id = persona.Id }, persona);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PersonaDto>> UpdatePersona(int id, UpdatePersonaDto updatePersonaDto)
    {
        try
        {
            var persona = await _personaService.UpdatePersonaAsync(id, updatePersonaDto);
            if (persona == null) return NotFound();
            return Ok(persona);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeletePersona(int id)
    {
        var result = await _personaService.DeletePersonaAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PersonaDto>>> SearchPersonas(
        [FromQuery] string? nombre, 
        [FromQuery] bool? estado, 
        [FromQuery] int? edadMin, 
        [FromQuery] int? edadMax)
    {
        var personas = await _personaService.SearchPersonasAsync(nombre, estado, edadMin, edadMax);
        return Ok(personas);
    }
}