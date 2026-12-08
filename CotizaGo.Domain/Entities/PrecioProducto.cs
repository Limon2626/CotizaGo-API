using System;

namespace CotizaGo.Domain.Entities;

public class PrecioProducto
{
    public int IdPrecio { get; set; }
    public int IdSucursal { get; set; }
    public int IdProducto { get; set; }
    public decimal Precio { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public bool Activo { get; set; } = true;
}
