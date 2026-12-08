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
        // IDs reservados para el catálogo de demostración ampliado.
        (int Id,int Categoria,string Nombre,string Descripcion,int Norte,int Central)[] extras=[
            (101,1,"Varilla corrugada 3/8 pulgada","Barra de acero de 20 pies",38000,36500),
            (102,1,"Block de hormigón 6 pulgadas","Unidad para mampostería",6500,7000),
            (103,2,"Martillo de uña 16 oz","Mango antideslizante",65000,59000),
            (104,2,"Cinta métrica 5 m","Cinta retráctil",35000,39000),
            (105,3,"Rodillo para pintura 9 pulgadas","Rodillo con mango",28000,25000),
            (106,3,"Brocha de pintura 3 pulgadas","Brocha para superficies y bordes",19000,21500),
            (107,4,"Interruptor sencillo 15 A","Interruptor de pared",14500,13000),
            (108,4,"Tomacorriente doble 15 A","Tomacorriente de pared",22000,24000),
            (109,5,"Codo PVC 1/2 pulgada 90 grados","Accesorio para tubería PVC",3500,3000),
            (110,6,"Tijera de podar 8 pulgadas","Herramienta manual de jardinería",78000,72500)
        ];
        foreach(var p in extras)
        {
            var doc=ctx.Document("productos",p.Id);
            await ctx.Db.RunTransactionAsync(async tx=>{
                var product=await tx.GetSnapshotAsync(doc,ct);
                var n=ctx.Collection("precios").Document($"1_{p.Id}");
                var c=ctx.Collection("precios").Document($"2_{p.Id}");
                var pn=await tx.GetSnapshotAsync(n,ct);
                var pc=await tx.GetSnapshotAsync(c,ct);
                if(product.Exists && FirestoreContext.Optional(product,"nombre")!=p.Nombre)return false;
                if(!product.Exists)tx.Create(doc,new Dictionary<string,object>{{"id",p.Id},{"idCategoria",p.Categoria},{"nombre",p.Nombre},{"descripcion",p.Descripcion},{"activo",true}});
                if(!pn.Exists)tx.Create(n,new Dictionary<string,object>{{"idSucursal",1},{"idProducto",p.Id},{"precioCentavos",p.Norte},{"activo",true}});
                if(!pc.Exists)tx.Create(c,new Dictionary<string,object>{{"idSucursal",2},{"idProducto",p.Id},{"precioCentavos",p.Central},{"activo",true}});
                return true;
            },cancellationToken:ct);
        }
    }
}
