using System;

namespace CotizaGo.Domain.Entities;

public class CotizacionDetalle
{
    public int IdDetalle { get; set; }
    public int IdCotizacion { get; set; }
    public int IdProducto { get; set; }
    public int IdSucursal { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}
