using System.ComponentModel.DataAnnotations;
namespace CotizaGo.Application.DTOs;
public record LoginDto([Required, EmailAddress, MaxLength(150)] string Correo, [Required, MaxLength(128)] string Password);
public record RegistroDto([Required, MaxLength(100)] string Nombre, [Required, MaxLength(100)] string Apellido, [Required, EmailAddress, MaxLength(150)] string Correo, [Required, StringLength(128, MinimumLength=8)] string Password, [MaxLength(25)] string? Telefono);
public record UsuarioDto(int Id, string Nombre, string Apellido, string Correo, string Rol);
public record SesionDto(string Token, UsuarioDto Usuario, DateTime Expira);
