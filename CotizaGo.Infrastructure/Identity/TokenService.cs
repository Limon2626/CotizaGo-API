using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
namespace CotizaGo.Infrastructure.Identity;
public class TokenService(IConfiguration config) : ITokenService
{
    public SesionDto Crear(UsuarioDto usuario)
    {
        var key=config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no configurada.");
        if(Encoding.UTF8.GetByteCount(key)<32)throw new InvalidOperationException("Jwt:Key debe tener al menos 32 bytes.");
        var expira=DateTime.UtcNow.AddHours(1);
        var claims=new[]{new Claim(JwtRegisteredClaimNames.Sub,usuario.Id.ToString()),new Claim(ClaimTypes.Name,usuario.Nombre),new Claim(ClaimTypes.Role,usuario.Rol),new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())};
        var token=new JwtSecurityToken(config["Jwt:Issuer"] ?? "CotizaGo",config["Jwt:Audience"] ?? "CotizaGo-Web",claims,expires:expira,signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256));
        return new SesionDto(new JwtSecurityTokenHandler().WriteToken(token),usuario,expira);
    }
}
