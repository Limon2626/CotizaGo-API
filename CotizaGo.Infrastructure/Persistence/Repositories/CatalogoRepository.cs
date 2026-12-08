using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
namespace CotizaGo.Infrastructure.Persistence.Repositories;
public class CatalogoRepository(CotizaGoDbContext db) : ICatalogoRepository
{
    public async Task<IReadOnlyList<CategoriaDto>> CategoriasAsync(CancellationToken ct) =>
        await db.Categorias.Where(c=>c.Activo).OrderBy(c=>c.Nombre).Select(c=>new CategoriaDto(c.Id,c.Nombre,c.Descripcion)).ToListAsync(ct);
    public async Task<IReadOnlyList<ProductoDto>> ProductosAsync(string? buscar,int? categoriaId,CancellationToken ct)
    {
        var q=db.Productos.AsNoTracking().Where(p=>p.Activo && p.Categoria.Activo);
        if(categoriaId.HasValue) q=q.Where(p=>p.CategoriaId==categoriaId.Value);
        if(!string.IsNullOrWhiteSpace(buscar)) q=q.Where(p=>p.Nombre.Contains(buscar) || (p.Descripcion!=null && p.Descripcion.Contains(buscar)));
        var productos=await q.OrderBy(p=>p.Nombre).Select(p=>new {p.Id,p.Nombre,Categoria=p.Categoria.Nombre,p.Descripcion,p.ImagenUrl}).ToListAsync(ct);
        var ids=productos.Select(p=>p.Id).ToArray();
        var ofertas=await (from p in db.Precios join s in db.Sucursales on p.IdSucursal equals s.IdSucursal join f in db.Ferreterias on s.IdFerreteria equals f.IdFerreteria where ids.Contains(p.IdProducto) && p.Activo && s.Activo && f.Activo orderby p.Precio select new {p.IdProducto,Oferta=new OfertaDto(s.IdSucursal,f.Nombre,s.Nombre,p.Precio)}).ToListAsync(ct);
        var grupos=ofertas.ToLookup(o=>o.IdProducto,o=>o.Oferta);
        return productos.Select(p=>new ProductoDto(p.Id,p.Nombre,p.Categoria,p.Descripcion,p.ImagenUrl,grupos[p.Id].ToList())).ToList();
    }
    public async Task<ProductoDto?> ProductoAsync(int id,CancellationToken ct)
    {
        var p=await db.Productos.AsNoTracking().Where(p=>p.Id==id && p.Activo && p.Categoria.Activo).Select(p=>new {p.Id,p.Nombre,Categoria=p.Categoria.Nombre,p.Descripcion,p.ImagenUrl}).FirstOrDefaultAsync(ct);
        if(p is null)return null;
        var ofertas=await (from o in db.Precios join s in db.Sucursales on o.IdSucursal equals s.IdSucursal join f in db.Ferreterias on s.IdFerreteria equals f.IdFerreteria where o.IdProducto==id && o.Activo && s.Activo && f.Activo orderby o.Precio select new OfertaDto(s.IdSucursal,f.Nombre,s.Nombre,o.Precio)).ToListAsync(ct);
        return new ProductoDto(p.Id,p.Nombre,p.Categoria,p.Descripcion,p.ImagenUrl,ofertas);
    }
    public async Task<IReadOnlyList<FerreteriaDto>> FerreteriasAsync(CancellationToken ct) =>
        await db.Ferreterias.Where(f=>f.Activo).OrderBy(f=>f.Nombre).Select(f=>new FerreteriaDto(f.IdFerreteria,f.Nombre,f.Telefono,f.SitioWeb)).ToListAsync(ct);
    public async Task<IReadOnlyList<SucursalDto>> SucursalesAsync(int? ferreteriaId,CancellationToken ct) =>
        await (from s in db.Sucursales join f in db.Ferreterias on s.IdFerreteria equals f.IdFerreteria where s.Activo && f.Activo && (!ferreteriaId.HasValue || s.IdFerreteria==ferreteriaId.Value) select new SucursalDto(s.IdSucursal,s.IdFerreteria,s.Nombre,s.Direccion,s.Latitud,s.Longitud)).ToListAsync(ct);
}
