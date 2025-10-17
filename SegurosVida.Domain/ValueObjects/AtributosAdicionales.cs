namespace SegurosVida.Domain.ValueObjects;

public class AtributosAdicionales
{
    public bool Maneja { get; set; }
    public bool UsaLentes { get; set; }
    public bool Diabetico { get; set; }
    public string? OtrasEnfermedades { get; set; }

    public AtributosAdicionales() { }

    public AtributosAdicionales(bool maneja, bool usaLentes, bool diabetico, string? otrasEnfermedades = null)
    {
        Maneja = maneja;
        UsaLentes = usaLentes;
        Diabetico = diabetico;
        OtrasEnfermedades = otrasEnfermedades;
    }
}