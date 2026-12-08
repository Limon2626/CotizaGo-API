using System;

namespace CotizaGo.Domain.Entities;

public class Ferreteria
{
    public int IdFerreteria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? RNC { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? SitioWeb { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; } = true;
}
