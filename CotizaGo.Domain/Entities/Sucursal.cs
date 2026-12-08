using System;

namespace CotizaGo.Domain.Entities;

public class Sucursal
{
    public int IdSucursal { get; set; }
    public int IdFerreteria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public bool Activo { get; set; } = true;
}
