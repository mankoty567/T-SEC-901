using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Models;

public class UserData
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string MacAdress { get; set; }

    public string[] PrivateKeys { get; set; } = null!;

    public string[] Logins { get; set; } = null!;

    public object Passwords { get; set; } = null!;

    public string[] Mails { get; set; } = null!;

    public string[] Phones { get; set; } = null!;

    public string[] BankInformations { get; set; } = null!;


    public string[] Files { get; set; } = null!;


    public string[] Others { get; set; } = null!;

}