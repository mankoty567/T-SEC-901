using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Models;

public class UserData
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string[] privateKeys { get; set; } = null!;

    public string[] logins { get; set; } = null!;

    public string[] passwords { get; set; } = null!;

    public string[] mails { get; set; } = null!;

    public string[] phones { get; set; } = null!;

    public string[] bankdata { get; set; } = null!;


    public string[] files { get; set; } = null!;


    public string[] others { get; set; } = null!;

}