using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using Google.Cloud.Firestore;
using static CotizaGo.Infrastructure.Firebase.FirestoreContext;
namespace CotizaGo.Infrastructure.Firebase;
public class FirestoreCatalogoRepository(FirestoreContext ctx) : ICatalogoRepository
{
    private async Task<IReadOnlyList<DocumentSnapshot>> Read(string name,CancellationToken ct) =>
        (await ctx.Collection(name).WhereEqualTo("activo",true).GetSnapshotAsync(ct)).Documents;
    public async Task<IReadOnlyList<CategoriaDto>> CategoriasAsync(CancellationToken ct) =>
        (await Read("categorias",ct)).Select(d=>new CategoriaDto(Int(d,"id"),d.GetValue<string>("nombre"),Optional(d,"descripcion"))).OrderBy(d=>d.Nombre).ToList();
    public async Task<IReadOnlyList<FerreteriaDto>> FerreteriasAsync(CancellationToken ct) =>
        (await Read("ferreterias",ct)).Select(d=>new FerreteriaDto(Int(d,"id"),d.GetValue<string>("nombre"),Optional(d,"telefono"),Optional(d,"sitioWeb"))).ToList();
    public async Task<IReadOnlyList<SucursalDto>> SucursalesAsync(int? ferreteriaId,CancellationToken ct)
    {
        var stores=(await FerreteriasAsync(ct)).Select(f=>f.Id).ToHashSet();
        return (await Read("sucursales",ct)).Where(d=>stores.Contains(Int(d,"idFerreteria")) && (!ferreteriaId.HasValue || Int(d,"idFerreteria")==ferreteriaId.Value)).Select(d=>new SucursalDto(Int(d,"id"),Int(d,"idFerreteria"),d.GetValue<string>("nombre"),Optional(d,"direccion"),d.TryGetValue<double>("latitud",out var lat)?(decimal?)lat:null,d.TryGetValue<double>("longitud",out var lon)?(decimal?)lon:null)).ToList();
    }
    public async Task<IReadOnlyList<ProductoDto>> ProductosAsync(string? buscar,int? categoriaId,CancellationToken ct)
    {
        var cats=(await CategoriasAsync(ct)).ToDictionary(c=>c.Id);
        var stores=(await FerreteriasAsync(ct)).ToDictionary(f=>f.Id);
        var branches=(await SucursalesAsync(null,ct)).ToDictionary(s=>s.Id);
        var offers=(await Read("precios",ct)).Where(d=>branches.ContainsKey(Int(d,"idSucursal"))).ToLookup(d=>Int(d,"idProducto"));
        return (await Read("productos",ct)).Where(d=>cats.ContainsKey(Int(d,"idCategoria")) && (!categoriaId.HasValue || Int(d,"idCategoria")==categoriaId.Value) && (string.IsNullOrWhiteSpace(buscar)||d.GetValue<string>("nombre").Contains(buscar,StringComparison.OrdinalIgnoreCase)||(Optional(d,"descripcion")??"").Contains(buscar,StringComparison.OrdinalIgnoreCase))).Select(d=>new ProductoDto(Int(d,"id"),d.GetValue<string>("nombre"),cats[Int(d,"idCategoria")].Nombre,Optional(d,"descripcion"),Optional(d,"imagenUrl"),offers[Int(d,"id")].Select(o=>{var s=branches[Int(o,"idSucursal")];return new OfertaDto(s.Id,stores[s.IdFerreteria].Nombre,s.Nombre,Money(o,"precioCentavos"));}).OrderBy(o=>o.Precio).ToList())).OrderBy(p=>p.Nombre).ToList();
    }
    public async Task<ProductoDto?> ProductoAsync(int id,CancellationToken ct)=>(await ProductosAsync(null,null,ct)).FirstOrDefault(p=>p.Id==id);
}
