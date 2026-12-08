using CotizaGo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace CotizaGo.Api.Controllers;
[ApiController, Route("api"), AllowAnonymous]
public class CatalogoController(CatalogoService service) : ControllerBase
{
    [HttpGet("categorias")]
    public async Task<IActionResult> Categorias(CancellationToken ct)=>Ok(await service.CategoriasAsync(ct));
    [HttpGet("productos")]
    public async Task<IActionResult> Productos([FromQuery] string? buscar,[FromQuery] int? categoriaId,CancellationToken ct)=>Ok(await service.ProductosAsync(buscar,categoriaId,ct));
    [HttpGet("productos/{id:int}")]
    public async Task<IActionResult> Producto(int id,CancellationToken ct)=>Ok(await service.ProductoAsync(id,ct));
    [HttpGet("ferreterias")]
    public async Task<IActionResult> Ferreterias(CancellationToken ct)=>Ok(await service.FerreteriasAsync(ct));
    [HttpGet("sucursales")]
    public async Task<IActionResult> Sucursales([FromQuery] int? ferreteriaId,CancellationToken ct)=>Ok(await service.SucursalesAsync(ferreteriaId,ct));
    [HttpGet("comparacion/{productoId:int}")]
    public async Task<IActionResult> Comparacion(int productoId,CancellationToken ct)
    {
        var producto=await service.ProductoAsync(productoId,ct);
        var ofertas=producto.Ofertas.OrderBy(o=>o.Precio).ToArray();
        return Ok(new { producto, ofertas, mejorPrecio=ofertas.FirstOrDefault()?.Precio, ahorro=ofertas.Length==0?0m:ofertas[^1].Precio-ofertas[0].Precio });
    }
}
