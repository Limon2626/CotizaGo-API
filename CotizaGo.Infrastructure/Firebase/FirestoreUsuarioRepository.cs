using Google.Cloud.Firestore;
using CotizaGo.Domain.Entities;
using CotizaGo.Application.Interfaces.Repositories;
using CotizaGo.Application.Common.Exceptions;
using static CotizaGo.Infrastructure.Firebase.FirestoreContext;
namespace CotizaGo.Infrastructure.Firebase;
public class FirestoreUsuarioRepository(FirestoreContext ctx):IUsuarioRepository
{
    private static Usuario Map(DocumentSnapshot d)=>new(){IdUsuario=Int(d,"id"),IdRol=Int(d,"idRol"),Nombre=d.GetValue<string>("nombre"),Apellido=d.GetValue<string>("apellido"),Correo=d.GetValue<string>("correo"),PasswordHash=d.GetValue<string>("passwordHash"),Telefono=Optional(d,"telefono"),FechaRegistro=d.GetValue<Timestamp>("fechaRegistro").ToDateTime(),Activo=d.GetValue<bool>("activo")};
    private static Rol Role(DocumentSnapshot d)=>new(){IdRol=Int(d,"id"),Nombre=d.GetValue<string>("nombre"),Activo=d.GetValue<bool>("activo")};
    private DocumentReference Email(string correo)=>ctx.Collection("usuariosCorreos").Document(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(correo))));
    public async Task<Usuario?> BuscarPorCorreoAsync(string correo,CancellationToken ct)
    {
        var index=await Email(correo).GetSnapshotAsync(ct);
        if(!index.Exists)return null;
        var d=await ctx.Document("usuarios",Int(index,"id")).GetSnapshotAsync(ct);
        return d.Exists?Map(d):null;
    }
    public async Task<Rol?> BuscarRolAsync(string nombre,CancellationToken ct)
    {
        var q=await ctx.Collection("roles").WhereEqualTo("nombre",nombre).Limit(1).GetSnapshotAsync(ct);
        return q.Count==0?null:Role(q.Documents[0]);
    }
    public async Task<Rol?> ObtenerRolAsync(int id,CancellationToken ct)
    {
        var d=await ctx.Document("roles",id).GetSnapshotAsync(ct);
        return d.Exists?Role(d):null;
    }
    public async Task<Usuario> CrearAsync(Usuario u,CancellationToken ct)
    {
        var id=await ctx.Db.RunTransactionAsync(async tx=>{
            var email=Email(u.Correo);
            if((await tx.GetSnapshotAsync(email,ct)).Exists)throw new ConflictoException("Correo ya registrado.");
            var next=await NextId(tx,ctx.Collection("contadores").Document("usuarios"),ct);
            var data=new Dictionary<string,object>{{"id",next},{"idRol",u.IdRol},{"nombre",u.Nombre},{"apellido",u.Apellido},{"correo",u.Correo},{"passwordHash",u.PasswordHash},{"fechaRegistro",Timestamp.FromDateTime(u.FechaRegistro)},{"activo",u.Activo}};
            if(u.Telefono!=null)data["telefono"]=u.Telefono;
            tx.Create(ctx.Document("usuarios",next),data);
            tx.Create(email,new Dictionary<string,object>{{"id",next}});
            return next;
        },cancellationToken:ct);
        u.IdUsuario=id;return u;
    }
}
