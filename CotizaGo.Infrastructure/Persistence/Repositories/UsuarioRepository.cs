using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
using CotizaGo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace CotizaGo.Infrastructure.Persistence.Repositories;
public class UsuarioRepository(CotizaGoDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> BuscarPorCorreoAsync(string correo,CancellationToken ct)=>db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u=>u.Correo==correo,ct);
    public Task<Rol?> BuscarRolAsync(string nombre,CancellationToken ct)=>db.Roles.AsNoTracking().FirstOrDefaultAsync(r=>r.Nombre==nombre,ct);
    public Task<Rol?> ObtenerRolAsync(int id,CancellationToken ct)=>db.Roles.AsNoTracking().FirstOrDefaultAsync(r=>r.IdRol==id,ct);
    public async Task<Usuario> CrearAsync(Usuario usuario,CancellationToken ct)
    {
        db.Usuarios.Add(usuario);
        try {await db.SaveChangesAsync(ct);}
        catch(DbUpdateException e) when(e.InnerException is SqlException sql && sql.Number is 2601 or 2627) {throw new ConflictoException("Correo ya registrado.");}
        return usuario;
    }
}
