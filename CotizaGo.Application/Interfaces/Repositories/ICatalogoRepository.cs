using CotizaGo.Application.DTOs;
namespace CotizaGo.Application.Interfaces.Repositories;
public interface ICatalogoRepository
{
    Task<IReadOnlyList<CategoriaDto>> CategoriasAsync(CancellationToken ct);
    Task<IReadOnlyList<ProductoDto>> ProductosAsync(string? buscar, int? categoriaId, CancellationToken ct);
    Task<ProductoDto?> ProductoAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<FerreteriaDto>> FerreteriasAsync(CancellationToken ct);
    Task<IReadOnlyList<SucursalDto>> SucursalesAsync(int? ferreteriaId, CancellationToken ct);
}
