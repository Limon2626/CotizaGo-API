using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Interfaces.Services;
using CotizaGo.Application.Services;
using CotizaGo.Infrastructure.Identity;
using CotizaGo.Infrastructure.Persistence;
using CotizaGo.Infrastructure.Persistence.Repositories;
using Google.Cloud.Firestore;
using CotizaGo.Infrastructure.Firebase;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace CotizaGo.Infrastructure.DependencyInjection;
public static class InfrastructureExtensions
{
    public static IServiceCollection AddCotizaGoInfrastructure(this IServiceCollection services,IConfiguration config)
    {
        services.AddSingleton(_ => FirestoreDb.Create(config["Firebase:ProjectId"] ?? throw new InvalidOperationException("Firebase:ProjectId no configurado.")));
        services.AddSingleton<FirestoreContext>();
        services.AddScoped<ICatalogoRepository,FirestoreCatalogoRepository>();
        services.AddScoped<IUsuarioRepository,FirestoreUsuarioRepository>();
        services.AddScoped<ICotizacionRepository,FirestoreCotizacionRepository>();
        services.AddScoped<IPasswordService,PasswordService>();
        services.AddScoped<ITokenService,TokenService>();
        services.AddScoped<CatalogoService>();
        services.AddScoped<AuthService>();
        services.AddScoped<CotizacionService>();
        return services;
    }
}
