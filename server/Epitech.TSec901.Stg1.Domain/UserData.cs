using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Epitech.TSec901.Stg1.Domain
{
    public class UserData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        /// <summary>
        /// <summary>
        /// MAC address of the target device.
        /// </summary>
        public string MacAddress { get; set; } = string.Empty;

        /// <summary>
        /// List of private keys (e.g., PGP, SSH).
        /// </summary>
        public List<string> PrivateKeys { get; set; } = [];

        /// <summary>
        /// Collected identifiers (logins).
        /// </summary>
        public List<string> Logins { get; set; } = [];

        /// <summary>
        /// Passwords associated with identifiers.
        /// </summary>
        public List<string> Passwords { get; set; } = [];

        /// <summary>
        /// Email addresses found.
        /// </summary>
        public List<string> Emails { get; set; } = [];

        /// <summary>
        /// Phone numbers retrieved.
        /// </summary>
        public List<string> PhoneNumbers { get; set; } = [];

        /// <summary>
        /// Banking information found (e.g., card numbers).
        /// </summary>
        public List<string> BankDetails { get; set; } = [];

        /// <summary>
        /// List of collected file paths.
        /// </summary>
        public List<string> FilePaths { get; set; } = [];

        /// <summary>
        /// Other sensitive data (e.g., cookies, access tokens).
        /// </summary>
        public List<string> Miscellaneous { get; set; } = [];
    }
}
