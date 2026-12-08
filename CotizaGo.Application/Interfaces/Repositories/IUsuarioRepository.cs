using CotizaGo.Domain.Entities;
namespace CotizaGo.Application.Interfaces.Repositories;
public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorCorreoAsync(string correo, CancellationToken ct);
    Task<Rol?> BuscarRolAsync(string nombre, CancellationToken ct);
    Task<Usuario> CrearAsync(Usuario usuario, CancellationToken ct);
    Task<Rol?> ObtenerRolAsync(int id, CancellationToken ct);
}
