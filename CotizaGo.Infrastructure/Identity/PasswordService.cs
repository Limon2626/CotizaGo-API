using CotizaGo.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
namespace CotizaGo.Infrastructure.Identity;
public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> hasher = new();
    private readonly object usuario = new();
    public string Hash(string password)=>hasher.HashPassword(usuario,password);
    public bool Verificar(string hash,string password)
    {
        try {return hasher.VerifyHashedPassword(usuario,hash,password)!=PasswordVerificationResult.Failed;}
        catch(FormatException){return false;}
    }
}
