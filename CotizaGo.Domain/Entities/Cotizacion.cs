using System;

namespace CotizaGo.Domain.Entities;

public class Cotizacion
{
    public int IdCotizacion { get; set; }
    public int IdUsuario { get; set; }
    public DateTime Fecha { get; set; }
}
