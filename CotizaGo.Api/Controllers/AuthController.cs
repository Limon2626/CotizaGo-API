using CotizaGo.Application.DTOs;
using CotizaGo.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace CotizaGo.Api.Controllers;
[ApiController, Route("api/auth"), AllowAnonymous]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<SesionDto>> Login(LoginDto dto,CancellationToken ct)=>Ok(await service.LoginAsync(dto,ct));
    [HttpPost("register")]
    public async Task<ActionResult<SesionDto>> Register(RegistroDto dto,CancellationToken ct)=>StatusCode(201,await service.RegistrarAsync(dto,ct));
}
