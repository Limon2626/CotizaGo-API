using CotizaGo.Application.DTOs;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Interfaces.Services;
using CotizaGo.Application.Common.Exceptions;
using CotizaGo.Domain.Entities;
namespace CotizaGo.Application.Services;
public class AuthService(IUsuarioRepository repo, IPasswordService passwords, ITokenService tokens)
{
    public async Task<SesionDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var usuario = await repo.BuscarPorCorreoAsync(dto.Correo.Trim().ToLowerInvariant(), ct);
        if (usuario is null || !usuario.Activo || !passwords.Verificar(usuario.PasswordHash, dto.Password))
            throw new CredencialesException();
        var rol = await repo.ObtenerRolAsync(usuario.IdRol, ct);
        if (rol is null || !rol.Activo) throw new CredencialesException();
        return tokens.Crear(new UsuarioDto(usuario.IdUsuario, usuario.Nombre, usuario.Apellido, usuario.Correo, rol.Nombre));
    }
    public async Task<SesionDto> RegistrarAsync(RegistroDto dto, CancellationToken ct)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Apellido) || dto.Password.Length < 8)
            throw new NegocioException("Datos de registro inválidos.");
        if (await repo.BuscarPorCorreoAsync(correo, ct) is not null) throw new ConflictoException("Correo ya registrado.");
        var rol = await repo.BuscarRolAsync("Cliente", ct);
        if (rol is null || !rol.Activo) throw new InvalidOperationException("Rol Cliente no configurado.");
        var usuario = await repo.CrearAsync(new Usuario {
            IdRol = rol.IdRol, Nombre = dto.Nombre.Trim(), Apellido = dto.Apellido.Trim(),
            Correo = correo, PasswordHash = passwords.Hash(dto.Password), Telefono = dto.Telefono?.Trim(),
            FechaRegistro = DateTime.UtcNow, Activo = true
        }, ct);
        return tokens.Crear(new UsuarioDto(usuario.IdUsuario, usuario.Nombre, usuario.Apellido, usuario.Correo, rol.Nombre));
    }
}
