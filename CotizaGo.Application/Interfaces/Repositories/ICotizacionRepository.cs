using CotizaGo.Application.DTOs;
namespace CotizaGo.Application.Interfaces.Repositories;
public interface ICotizacionRepository
{
    Task<CotizacionDto> CrearAsync(int usuarioId, IReadOnlyList<PartidaSolicitudDto> partidas, CancellationToken ct);
    Task<IReadOnlyList<CotizacionDto>> ListarAsync(int usuarioId, CancellationToken ct);
    Task<CotizacionDto> ActualizarAsync(int usuarioId,int id,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct);
    Task<bool> EliminarAsync(int usuarioId, int id, CancellationToken ct);
}
