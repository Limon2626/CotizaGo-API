using System.ComponentModel.DataAnnotations;
using CotizaGo.Infrastructure.Firebase;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CotizaGo.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles="Administrador")]
public class AdminController(FirestoreContext ctx):ControllerBase
{
    public record Categoria([Required,StringLength(100)] string Nombre);
    public record Producto([Required,StringLength(150)] string Nombre,[Range(1,int.MaxValue)] int IdCategoria,[StringLength(500)] string? Descripcion);
    public record Ferreteria([Required,StringLength(150)] string Nombre);
    public record Sucursal([Required,StringLength(150)] string Nombre,[Range(1,int.MaxValue)] int IdFerreteria,string? Direccion,[Range(-90,90)] double? Latitud,[Range(-180,180)] double? Longitud);
    public record Precio([Range(1,int.MaxValue)] int IdProducto,[Range(1,int.MaxValue)] int IdSucursal,[Range(typeof(decimal),"0.01","100000000")] decimal Monto);
    private async Task<IActionResult> Save(string collection,int id,Dictionary<string,object> data,CancellationToken ct)
    {
        if(id<=0)return BadRequest("ID inválido.");
        data["id"]=id;data["activo"]=true;
        await ctx.Document(collection,id).SetAsync(data,SetOptions.MergeAll,ct);
        return NoContent();
    }
    private async Task<bool> Exists(string collection,int id,CancellationToken ct)
    {
        var d=await ctx.Document(collection,id).GetSnapshotAsync(ct);
        return d.Exists && d.TryGetValue<bool>("activo",out var active)&&active;
    }
    [HttpPut("categorias/{id:int}")]
    public Task<IActionResult> CategoriaPut(int id,Categoria dto,CancellationToken ct)=>Save("categorias",id,new(){{"nombre",dto.Nombre.Trim()}},ct);
    [HttpPut("ferreterias/{id:int}")]
    public Task<IActionResult> FerreteriaPut(int id,Ferreteria dto,CancellationToken ct)=>Save("ferreterias",id,new(){{"nombre",dto.Nombre.Trim()}},ct);
    [HttpPut("productos/{id:int}")]
    public async Task<IActionResult> ProductoPut(int id,Producto dto,CancellationToken ct)
    {
        if(!await Exists("categorias",dto.IdCategoria,ct))return BadRequest("Categoría inexistente.");
        return await Save("productos",id,new(){{"nombre",dto.Nombre.Trim()},{"idCategoria",dto.IdCategoria},{"descripcion",dto.Descripcion??""}},ct);
    }
    [HttpPut("sucursales/{id:int}")]
    public async Task<IActionResult> SucursalPut(int id,Sucursal dto,CancellationToken ct)
    {
        if(!await Exists("ferreterias",dto.IdFerreteria,ct))return BadRequest("Ferretería inexistente.");
        if(dto.Latitud.HasValue!=dto.Longitud.HasValue)return BadRequest("Indique ambas coordenadas.");
        var data=new Dictionary<string,object>{{"nombre",dto.Nombre.Trim()},{"idFerreteria",dto.IdFerreteria},{"direccion",dto.Direccion??""}};
        data["latitud"]=dto.Latitud.HasValue?(object)dto.Latitud.Value:FieldValue.Delete;
        data["longitud"]=dto.Longitud.HasValue?(object)dto.Longitud.Value:FieldValue.Delete;
        return await Save("sucursales",id,data,ct);
    }
    [HttpPut("precios")]
    public async Task<IActionResult> PrecioPut(Precio dto,CancellationToken ct)
    {
        if(!await Exists("productos",dto.IdProducto,ct)||!await Exists("sucursales",dto.IdSucursal,ct))return BadRequest("Producto o sucursal inexistente.");
        await ctx.Collection("precios").Document($"{dto.IdSucursal}_{dto.IdProducto}").SetAsync(new Dictionary<string,object>{{"idProducto",dto.IdProducto},{"idSucursal",dto.IdSucursal},{"precioCentavos",checked((long)decimal.Round(dto.Monto*100,0,MidpointRounding.AwayFromZero))},{"activo",true}},SetOptions.MergeAll,ct);
        return NoContent();
    }
}
