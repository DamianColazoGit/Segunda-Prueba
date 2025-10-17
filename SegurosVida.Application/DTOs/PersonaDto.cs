using SegurosVida.Domain.Enums;
using SegurosVida.Domain.ValueObjects;

namespace SegurosVida.Application.DTOs;

public class PersonaDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public int Edad { get; set; }
    public Genero Genero { get; set; } = Genero.Masculino;
    public bool Estado { get; set; }
    public AtributosAdicionales AtributosAdicionales { get; set; } = new();
}

public class CreatePersonaDto
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public int Edad { get; set; }
    public Genero Genero { get; set; } = Genero.Masculino;
    public bool Estado { get; set; } = true;
    public AtributosAdicionales AtributosAdicionales { get; set; } = new();
}

public class UpdatePersonaDto
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public int Edad { get; set; }
    public Genero Genero { get; set; } = Genero.Masculino;
    public bool Estado { get; set; }
    public AtributosAdicionales AtributosAdicionales { get; set; } = new();
}