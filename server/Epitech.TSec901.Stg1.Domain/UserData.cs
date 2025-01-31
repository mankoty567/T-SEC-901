using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Epitech.TSec901.Stg1.Domain
{
    [JsonObject(MemberSerialization.OptIn)]
    public class UserData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonProperty]
        public string Id { get; set; }

        [JsonProperty]
        public string MacAddress { get; set; } = string.Empty;

        [JsonProperty]
        public List<string> PrivateKeys { get; set; } = [];

        [JsonProperty]
        public List<string> Keyloggers { get; set; } = new();
    }
}
