using Google.Cloud.Firestore;
namespace CotizaGo.Infrastructure.Firebase;
public class FirestoreContext(FirestoreDb db)
{
    public FirestoreDb Db => db;
    public CollectionReference Collection(string name) => db.Collection(name);
    public DocumentReference Document(string name,int id) => Collection(name).Document(id.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static int Int(DocumentSnapshot d,string field)=>checked((int)d.GetValue<long>(field));
    public static string? Optional(DocumentSnapshot d,string field)=>d.TryGetValue<string>(field,out var value)?value:null;
    public static decimal Money(DocumentSnapshot d,string field)=>d.GetValue<long>(field)/100m;
    public static async Task<int> NextId(Transaction tx,DocumentReference counter,CancellationToken ct)
    {
        var snapshot=await tx.GetSnapshotAsync(counter,ct);
        var id=snapshot.Exists?checked(Int(snapshot,"value")+1):1;
        tx.Set(counter,new Dictionary<string,object>{{"value",id}});
        return id;
    }
}
