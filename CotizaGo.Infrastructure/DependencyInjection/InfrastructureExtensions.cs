using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Interfaces.Services;
using CotizaGo.Application.Services;
using CotizaGo.Infrastructure.Identity;
using CotizaGo.Infrastructure.Persistence;
using CotizaGo.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace CotizaGo.Infrastructure.DependencyInjection;
public static class InfrastructureExtensions
{
    public static IServiceCollection AddCotizaGoInfrastructure(this IServiceCollection services,IConfiguration config)
    {
        services.AddDbContext<CotizaGoDbContext>(options=>options.UseSqlServer(config.GetConnectionString("CotizaGo") ?? throw new InvalidOperationException("ConnectionStrings:CotizaGo no configurada.")));
        services.AddScoped<ICatalogoRepository,CatalogoRepository>();
        services.AddScoped<IUsuarioRepository,UsuarioRepository>();
        services.AddScoped<ICotizacionRepository,CotizacionRepository>();
        services.AddScoped<IPasswordService,PasswordService>();
        services.AddScoped<ITokenService,TokenService>();
        services.AddScoped<CatalogoService>();
        services.AddScoped<AuthService>();
        services.AddScoped<CotizacionService>();
        return services;
    }
}
