using CotizaGo.Application.DTOs;
using CotizaGo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CotizaGo.Application.Common.Exceptions;
namespace CotizaGo.Api.Controllers;
[ApiController, Route("api/cotizaciones"), Authorize(Roles="Cliente,Administrador,Ferreteria")]
public class CotizacionesController(CotizacionService service) : ControllerBase
{
    private int UsuarioId()=>int.TryParse(User.FindFirstValue("sub"),out var id) && id>0?id:throw new CredencialesException();
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct)=>Ok(await service.ListarAsync(UsuarioId(),ct));
    [HttpPost]
    public async Task<IActionResult> Crear(CrearCotizacionDto dto,CancellationToken ct)=>StatusCode(201,await service.CrearAsync(UsuarioId(),dto,ct));
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id,CrearCotizacionDto dto,CancellationToken ct)=>Ok(await service.ActualizarAsync(UsuarioId(),id,dto,ct));
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id,CancellationToken ct)
    {
        await service.EliminarAsync(UsuarioId(),id,ct);
        return NoContent();
    }
}
