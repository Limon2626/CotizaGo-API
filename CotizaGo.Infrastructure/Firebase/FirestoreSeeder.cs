using Google.Cloud.Firestore;
namespace CotizaGo.Infrastructure.Firebase;
public class FirestoreSeeder(FirestoreContext ctx)
{
    public async Task SeedAsync(CancellationToken ct=default)
    {
        async Task Add(string collection,string id,Dictionary<string,object> data)
        {
            var doc=ctx.Collection(collection).Document(id);
            await ctx.Db.RunTransactionAsync(async tx=>{
                if(!(await tx.GetSnapshotAsync(doc,ct)).Exists)tx.Create(doc,data);
                return true;
            },cancellationToken:ct);
        }
        string[] roles=["Administrador","Cliente","Ferreteria"];
        for(int i=0;i<roles.Length;i++)await Add("roles",(i+1).ToString(),new(){{"id",i+1},{"nombre",roles[i]},{"activo",true}});
        string[] cats=["Construcción","Herramientas","Pinturas","Electricidad","Plomería","Jardinería"];
        string[] names=["Cemento gris 42.5 kg","Taladro inalámbrico 20 V","Pintura blanca 1 galón","Bombillo LED 12 W","Tubo PVC 1/2 pulgada","Manguera de jardín 15 m"];
        int[] norte=[52000,425000,125000,18000,21000,89000];
        int[] central=[49500,459000,119000,16500,19500,95000];
        for(int i=1;i<=2;i++)
        {
            await Add("ferreterias",i.ToString(),new(){{"id",i},{"nombre",i==1?"Demo Norte":"Demo Central"},{"activo",true}});
            await Add("sucursales",i.ToString(),new(){{"id",i},{"idFerreteria",i},{"nombre","Sucursal principal"},{"activo",true}});
        }
        for(int i=0;i<cats.Length;i++)
        {
            var id=i+1;
            await Add("categorias",id.ToString(),new(){{"id",id},{"nombre",cats[i]},{"activo",true}});
            await Add("productos",id.ToString(),new(){{"id",id},{"idCategoria",id},{"nombre",names[i]},{"activo",true}});
            await Add("precios",$"1_{id}",new(){{"idSucursal",1},{"idProducto",id},{"precioCentavos",norte[i]},{"activo",true}});
            await Add("precios",$"2_{id}",new(){{"idSucursal",2},{"idProducto",id},{"precioCentavos",central[i]},{"activo",true}});
        }
    }
}
