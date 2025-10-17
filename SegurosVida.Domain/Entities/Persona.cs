using SegurosVida.Domain.Enums;
using SegurosVida.Domain.ValueObjects;

namespace SegurosVida.Domain.Entities;

public class Persona
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public int Edad { get; set; }
    public Genero Genero { get; set; }
    public bool Estado { get; set; }
    public AtributosAdicionales AtributosAdicionales { get; set; } = new();

    // Constructor privado para EF
    public Persona() { }

    public Persona(string nombreCompleto, string identificacion, int edad, Genero genero, bool estado = true)
    {
        NombreCompleto = nombreCompleto;
        Identificacion = identificacion;
        Edad = edad;
        Genero = genero;
        Estado = estado;
    }

    public void Actualizar(string nombreCompleto, string identificacion, int edad, Genero genero, bool estado)
    {
        NombreCompleto = nombreCompleto;
        Identificacion = identificacion;
        Edad = edad;
        Genero = genero;
        Estado = estado;
    }

    public void ActualizarAtributos(AtributosAdicionales atributos)
    {
        AtributosAdicionales = atributos;
    }

    public void Desactivar()
    {
        Estado = false;
    }

    public void Activar()
    {
        Estado = true;
    }
}