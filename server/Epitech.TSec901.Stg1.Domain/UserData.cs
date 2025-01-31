using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Epitech.TSec901.Stg1.Domain
{
    public class UserData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string MacAddress { get; set; } = string.Empty;
        public List<string> PrivateKeys { get; set; } = [];
        public List<string> Keyloggers { get; set; } = new();
    }
}
