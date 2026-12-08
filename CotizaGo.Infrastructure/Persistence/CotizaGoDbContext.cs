using CotizaGo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace CotizaGo.Infrastructure.Persistence;
public class CotizaGoDbContext(DbContextOptions<CotizaGoDbContext> options) : DbContext(options)
{
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Ferreteria> Ferreterias => Set<Ferreteria>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<PrecioProducto> Precios => Set<PrecioProducto>();
    public DbSet<Cotizacion> Cotizaciones => Set<Cotizacion>();
    public DbSet<CotizacionDetalle> CotizacionDetalles => Set<CotizacionDetalle>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("dbo");
        b.Entity<Rol>(e => { e.ToTable("Roles"); e.HasKey(x=>x.IdRol); e.Property(x=>x.Nombre).HasMaxLength(50); e.Property(x=>x.Descripcion).HasMaxLength(200); e.HasIndex(x=>x.Nombre).IsUnique(); });
        b.Entity<Usuario>(e => { e.ToTable("Usuarios"); e.HasKey(x=>x.IdUsuario); e.Property(x=>x.Nombre).HasMaxLength(100); e.Property(x=>x.Apellido).HasMaxLength(100); e.Property(x=>x.Correo).HasMaxLength(150); e.Property(x=>x.PasswordHash).HasMaxLength(500); e.Property(x=>x.Telefono).HasMaxLength(25); e.HasIndex(x=>x.Correo).IsUnique(); e.HasOne<Rol>().WithMany().HasForeignKey(x=>x.IdRol).OnDelete(DeleteBehavior.NoAction); });
        b.Entity<Categoria>(e => { e.ToTable("Categorias"); e.HasKey(x=>x.Id); e.Property(x=>x.Id).HasColumnName("IdCategoria"); e.Property(x=>x.Nombre).HasMaxLength(100); e.Property(x=>x.Descripcion).HasMaxLength(300); e.HasIndex(x=>x.Nombre).IsUnique(); });
        b.Entity<Producto>(e => { e.ToTable("Productos"); e.HasKey(x=>x.Id); e.Property(x=>x.Id).HasColumnName("IdProducto"); e.Property(x=>x.CategoriaId).HasColumnName("IdCategoria"); e.Property(x=>x.Nombre).HasMaxLength(150); e.Property(x=>x.Descripcion).HasMaxLength(500); e.Property(x=>x.Codigo).HasMaxLength(50); e.Property(x=>x.ImagenUrl).HasMaxLength(500); e.HasOne(x=>x.Categoria).WithMany(x=>x.Productos).HasForeignKey(x=>x.CategoriaId).OnDelete(DeleteBehavior.NoAction); });
        b.Entity<Ferreteria>(e => { e.ToTable("Ferreterias"); e.HasKey(x=>x.IdFerreteria); e.Property(x=>x.Nombre).HasMaxLength(150); e.Property(x=>x.RNC).HasMaxLength(20); e.Property(x=>x.Telefono).HasMaxLength(25); e.Property(x=>x.Correo).HasMaxLength(150); e.Property(x=>x.SitioWeb).HasMaxLength(300); e.Property(x=>x.LogoUrl).HasMaxLength(500); });
        b.Entity<Sucursal>(e => { e.ToTable("Sucursales"); e.HasKey(x=>x.IdSucursal); e.Property(x=>x.Nombre).HasMaxLength(150); e.Property(x=>x.Direccion).HasMaxLength(300); e.Property(x=>x.Latitud).HasPrecision(9,6); e.Property(x=>x.Longitud).HasPrecision(9,6); e.HasOne<Ferreteria>().WithMany().HasForeignKey(x=>x.IdFerreteria).OnDelete(DeleteBehavior.NoAction); });
        b.Entity<PrecioProducto>(e => { e.ToTable("Precios"); e.HasKey(x=>x.IdPrecio); e.Property(x=>x.Precio).HasPrecision(18,2); e.HasIndex(x=>new{x.IdSucursal,x.IdProducto}).IsUnique(); e.HasOne<Sucursal>().WithMany().HasForeignKey(x=>x.IdSucursal).OnDelete(DeleteBehavior.NoAction); e.HasOne<Producto>().WithMany().HasForeignKey(x=>x.IdProducto).OnDelete(DeleteBehavior.NoAction); });
        b.Entity<Cotizacion>(e => { e.ToTable("Cotizaciones"); e.HasKey(x=>x.IdCotizacion); e.HasOne<Usuario>().WithMany().HasForeignKey(x=>x.IdUsuario).OnDelete(DeleteBehavior.NoAction); });
        b.Entity<CotizacionDetalle>(e => { e.ToTable("CotizacionDetalles"); e.HasKey(x=>x.IdDetalle); e.Property(x=>x.PrecioUnitario).HasPrecision(18,2); e.HasOne<Cotizacion>().WithMany().HasForeignKey(x=>x.IdCotizacion).OnDelete(DeleteBehavior.NoAction); e.HasOne<Producto>().WithMany().HasForeignKey(x=>x.IdProducto).OnDelete(DeleteBehavior.NoAction); e.HasOne<Sucursal>().WithMany().HasForeignKey(x=>x.IdSucursal).OnDelete(DeleteBehavior.NoAction); });
    }
}
