using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
namespace CotizaGo.Application.Services;
public class CotizacionService(ICotizacionRepository repo)
{
    public Task<CotizacionDto> CrearAsync(int usuarioId, CrearCotizacionDto solicitud, CancellationToken ct)
    {
        if (usuarioId <= 0) throw new CredencialesException();
        if (solicitud.Partidas is null || solicitud.Partidas.Count is < 1 or > 100 ||
            solicitud.Partidas.Any(p => p is null || p.IdProducto <= 0 || p.IdSucursal <= 0 || p.Cantidad is < 1 or > 100000))
            throw new NegocioException("Las partidas de la cotización no son válidas.");
        // El repositorio debe resolver los precios vigentes y guardar de forma atómica.
        return repo.CrearAsync(usuarioId, solicitud.Partidas, ct);
    }
    public Task<CotizacionDto> ActualizarAsync(int usuarioId,int id,CrearCotizacionDto solicitud,CancellationToken ct)
    {
        if(usuarioId<=0)throw new CredencialesException();
        if(solicitud.Partidas is null || solicitud.Partidas.Count is <1 or >100 || solicitud.Partidas.Any(p=>p is null || p.IdProducto<=0 || p.IdSucursal<=0 || p.Cantidad is <1 or >100000))throw new NegocioException("Partidas inválidas.");
        return repo.ActualizarAsync(usuarioId,id,solicitud.Partidas,ct);
    }
    public Task<IReadOnlyList<CotizacionDto>> ListarAsync(int usuarioId, CancellationToken ct) => repo.ListarAsync(usuarioId, ct);
    public async Task EliminarAsync(int usuarioId, int id, CancellationToken ct)
    {
        if (!await repo.EliminarAsync(usuarioId, id, ct)) throw new NoEncontradoException("Cotización no encontrada.");
    }
}
