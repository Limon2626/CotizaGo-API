using CotizaGo.Application.DTOs;
namespace CotizaGo.Application.Interfaces.Services;
public interface IPasswordService
{
    string Hash(string password);
    bool Verificar(string hash, string password);
}
public interface ITokenService
{
    SesionDto Crear(UsuarioDto usuario);
}
