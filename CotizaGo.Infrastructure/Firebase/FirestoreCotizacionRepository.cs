using Google.Cloud.Firestore;
using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
using static CotizaGo.Infrastructure.Firebase.FirestoreContext;
namespace CotizaGo.Infrastructure.Firebase;
public class FirestoreCotizacionRepository(FirestoreContext ctx):ICotizacionRepository
{
    public Task<CotizacionDto> CrearAsync(int usuarioId,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct)=>Guardar(usuarioId,null,partidas,ct);
    public Task<CotizacionDto> ActualizarAsync(int usuarioId,int id,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct)=>Guardar(usuarioId,id,partidas,ct);
    private Task<CotizacionDto> Guardar(int usuarioId,int? existente,IReadOnlyList<PartidaSolicitudDto> partidas,CancellationToken ct)=>ctx.Db.RunTransactionAsync(async tx=>{
        DocumentSnapshot? anterior=null;
        if(existente.HasValue){anterior=await tx.GetSnapshotAsync(ctx.Document("cotizaciones",existente.Value),ct);if(!anterior.Exists||Int(anterior,"idUsuario")!=usuarioId)throw new NoEncontradoException("Cotización no encontrada.");}
        var user=await tx.GetSnapshotAsync(ctx.Document("usuarios",usuarioId),ct);
        if(!user.Exists||!user.GetValue<bool>("activo"))throw new CredencialesException();
        var lines=new List<PartidaDto>();
        var data=new List<Dictionary<string,object>>();
        foreach(var p in partidas)
        {
            var price=await tx.GetSnapshotAsync(ctx.Collection("precios").Document($"{p.IdSucursal}_{p.IdProducto}"),ct);
            var product=await tx.GetSnapshotAsync(ctx.Document("productos",p.IdProducto),ct);
            var branch=await tx.GetSnapshotAsync(ctx.Document("sucursales",p.IdSucursal),ct);
            if(new[]{price,product,branch}.Any(d=>!d.Exists||!d.GetValue<bool>("activo")))throw new NegocioException("Oferta no disponible.");
            var store=await tx.GetSnapshotAsync(ctx.Document("ferreterias",Int(branch,"idFerreteria")),ct);
            var cat=await tx.GetSnapshotAsync(ctx.Document("categorias",Int(product,"idCategoria")),ct);
            if(new[]{store,cat}.Any(d=>!d.Exists||!d.GetValue<bool>("activo")))throw new NegocioException("Oferta no disponible.");
            var cents=price.GetValue<long>("precioCentavos");
            if(cents<=0)throw new NegocioException("Precio inválido.");
            var line=new PartidaDto(p.IdProducto,p.IdSucursal,product.GetValue<string>("nombre"),store.GetValue<string>("nombre"),p.Cantidad,cents/100m);
            lines.Add(line);
            data.Add(new(){{"idProducto",p.IdProducto},{"idSucursal",p.IdSucursal},{"nombre",line.Nombre},{"ferreteria",line.Ferreteria},{"cantidad",p.Cantidad},{"precioCentavos",cents}});
        }
        var id=existente??await NextId(tx,ctx.Collection("contadores").Document("cotizaciones"),ct);
        var fecha=anterior is null?DateTime.UtcNow:anterior.GetValue<Timestamp>("fecha").ToDateTime();
        tx.Set(ctx.Document("cotizaciones",id),new Dictionary<string,object>{{"id",id},{"idUsuario",usuarioId},{"fecha",Timestamp.FromDateTime(fecha)},{"partidas",data}});
        return new CotizacionDto(id,fecha,lines,lines.Sum(l=>l.Cantidad*l.PrecioUnitario));
    },cancellationToken:ct);
    public async Task<IReadOnlyList<CotizacionDto>> ListarAsync(int usuarioId,CancellationToken ct)
    {
        var q=await ctx.Collection("cotizaciones").WhereEqualTo("idUsuario",usuarioId).GetSnapshotAsync(ct);
        return q.Documents.Select(d=>{
            var lines=d.GetValue<List<Dictionary<string,object>>>("partidas").Select(l=>new PartidaDto(Convert.ToInt32(l["idProducto"]),Convert.ToInt32(l["idSucursal"]),(string)l["nombre"],(string)l["ferreteria"],Convert.ToInt32(l["cantidad"]),Convert.ToInt64(l["precioCentavos"])/100m)).ToList();
            return new CotizacionDto(Int(d,"id"),d.GetValue<Timestamp>("fecha").ToDateTime(),lines,lines.Sum(l=>l.Cantidad*l.PrecioUnitario));
        }).OrderByDescending(c=>c.Fecha).ToList();
    }
    public Task<bool> EliminarAsync(int usuarioId,int id,CancellationToken ct)=>ctx.Db.RunTransactionAsync(async tx=>{
        var doc=ctx.Document("cotizaciones",id);
        var d=await tx.GetSnapshotAsync(doc,ct);
        if(!d.Exists||Int(d,"idUsuario")!=usuarioId)return false;
        tx.Delete(doc);return true;
    },cancellationToken:ct);
}
