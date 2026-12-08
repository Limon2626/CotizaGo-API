using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
namespace CotizaGo.Application.Services;
public class CatalogoService(ICatalogoRepository repo)
{
    public Task<IReadOnlyList<CategoriaDto>> CategoriasAsync(CancellationToken ct) => repo.CategoriasAsync(ct);
    public Task<IReadOnlyList<ProductoDto>> ProductosAsync(string? buscar, int? categoriaId, CancellationToken ct) => repo.ProductosAsync(buscar?.Trim(), categoriaId, ct);
    public async Task<ProductoDto> ProductoAsync(int id, CancellationToken ct) => await repo.ProductoAsync(id, ct) ?? throw new NoEncontradoException("Producto no encontrado.");
    public Task<IReadOnlyList<FerreteriaDto>> FerreteriasAsync(CancellationToken ct) => repo.FerreteriasAsync(ct);
    public Task<IReadOnlyList<SucursalDto>> SucursalesAsync(int? ferreteriaId, CancellationToken ct) => repo.SucursalesAsync(ferreteriaId, ct);
}
