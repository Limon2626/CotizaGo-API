using System.ComponentModel.DataAnnotations;
namespace CotizaGo.Application.DTOs;
public record PartidaSolicitudDto([Range(1,int.MaxValue)] int IdProducto, [Range(1,int.MaxValue)] int IdSucursal, [Range(1,100000)] int Cantidad);
public record CrearCotizacionDto([Required, MinLength(1), MaxLength(100)] List<PartidaSolicitudDto> Partidas);
public record PartidaDto(int IdProducto, int IdSucursal, string Nombre, string Ferreteria, int Cantidad, decimal PrecioUnitario);
public record CotizacionDto(int Id, DateTime Fecha, IReadOnlyList<PartidaDto> Partidas, decimal Total);
