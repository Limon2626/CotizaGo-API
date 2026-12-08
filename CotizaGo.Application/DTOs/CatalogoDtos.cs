namespace CotizaGo.Application.DTOs;
public record CategoriaDto(int Id, string Nombre, string? Descripcion);
public record OfertaDto(int IdSucursal, string Ferreteria, string Sucursal, decimal Precio);
public record ProductoDto(int Id, string Nombre, string Categoria, string? Descripcion, string? ImagenUrl, IReadOnlyList<OfertaDto> Ofertas);
public record FerreteriaDto(int Id, string Nombre, string? Telefono, string? SitioWeb);
public record SucursalDto(int Id, int IdFerreteria, string Nombre, string? Direccion, decimal? Latitud, decimal? Longitud);
