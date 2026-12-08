using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
using CotizaGo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace CotizaGo.Infrastructure.Persistence.Repositories;
public class CotizacionRepository(CotizaGoDbContext db) : ICotizacionRepository
{
    public async Task<CotizacionDto> CrearAsync(int usuarioId,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct)
    {
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        if(!await db.Usuarios.AnyAsync(u=>u.IdUsuario==usuarioId && u.Activo,ct))throw new CredencialesException();
        var cot=new Cotizacion{IdUsuario=usuarioId,Fecha=DateTime.UtcNow};
        db.Cotizaciones.Add(cot);
        await db.SaveChangesAsync(ct);
        var resultado=new List<PartidaDto>();
        foreach(var p in partidas)
        {
            var oferta=await (from o in db.Precios join s in db.Sucursales on o.IdSucursal equals s.IdSucursal join f in db.Ferreterias on s.IdFerreteria equals f.IdFerreteria join prod in db.Productos on o.IdProducto equals prod.Id where o.IdProducto==p.IdProducto && o.IdSucursal==p.IdSucursal && o.Activo && s.Activo && f.Activo && prod.Activo && prod.Categoria.Activo select new {o.Precio,Producto=prod.Nombre,Ferreteria=f.Nombre}).SingleOrDefaultAsync(ct);
            if(oferta is null)throw new NegocioException("Una oferta ya no está disponible.");
            db.CotizacionDetalles.Add(new CotizacionDetalle{IdCotizacion=cot.IdCotizacion,IdProducto=p.IdProducto,IdSucursal=p.IdSucursal,Cantidad=p.Cantidad,PrecioUnitario=oferta.Precio});
            resultado.Add(new PartidaDto(p.IdProducto,p.IdSucursal,oferta.Producto,oferta.Ferreteria,p.Cantidad,oferta.Precio));
        }
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new CotizacionDto(cot.IdCotizacion,cot.Fecha,resultado,resultado.Sum(p=>p.Cantidad*p.PrecioUnitario));
    }
    public Task<CotizacionDto> ActualizarAsync(int usuarioId,int id,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct)=>throw new NotSupportedException("Edición disponible en Firestore.");
    public async Task<IReadOnlyList<CotizacionDto>> ListarAsync(int usuarioId,CancellationToken ct)
    {
        var cotizaciones=await db.Cotizaciones.AsNoTracking().Where(c=>c.IdUsuario==usuarioId).OrderByDescending(c=>c.Fecha).ToListAsync(ct);
        var ids=cotizaciones.Select(c=>c.IdCotizacion).ToArray();
        var detalles=await (from d in db.CotizacionDetalles join p in db.Productos on d.IdProducto equals p.Id join s in db.Sucursales on d.IdSucursal equals s.IdSucursal join f in db.Ferreterias on s.IdFerreteria equals f.IdFerreteria where ids.Contains(d.IdCotizacion) select new {d.IdCotizacion,Partida=new PartidaDto(d.IdProducto,d.IdSucursal,p.Nombre,f.Nombre,d.Cantidad,d.PrecioUnitario)}).ToListAsync(ct);
        var grupos=detalles.ToLookup(d=>d.IdCotizacion,d=>d.Partida);
        return cotizaciones.Select(c=>new CotizacionDto(c.IdCotizacion,c.Fecha,grupos[c.IdCotizacion].ToList(),grupos[c.IdCotizacion].Sum(d=>d.Cantidad*d.PrecioUnitario))).ToList();
    }
    public async Task<bool> EliminarAsync(int usuarioId,int id,CancellationToken ct)
    {
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var cot=await db.Cotizaciones.SingleOrDefaultAsync(c=>c.IdCotizacion==id && c.IdUsuario==usuarioId,ct);
        if(cot is null)return false;
        await db.CotizacionDetalles.Where(d=>d.IdCotizacion==id).ExecuteDeleteAsync(ct);
        db.Cotizaciones.Remove(cot);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }
}
