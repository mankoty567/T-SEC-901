using Epitech.TSec901.Stg1.Domain;
using Epitech.TSec901.Stg1.Repositories.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Epitech.TSec901.Stg1.Repositories
{
    public class UserDataRepository : IUserDataRepository
    {
        private readonly IMongoCollection<UserData> _collection;
        private readonly IConfiguration _configuration;

        public UserDataRepository(IOptions<UserDataDbSettings> config, IConfiguration configuration)
        {
            _configuration = configuration;

            var username = _configuration["MONGODB_ROOT_USERNAME"];
            var password = _configuration["MONGODB_ROOT_PASSWORD"];

            var connectionString = $"mongodb://{username}:{password}@mongo:27017";

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(config.Value.Database);

            _collection = database.GetCollection<UserData>(config.Value.Collection);
        }


        // Creating a new user
        public async Task CreateUserDataAsync(UserData userData)
        {
            if (userData == null) throw new ArgumentException(nameof(userData));
            await _collection.InsertOneAsync(userData).ConfigureAwait(false);
        }

        // Retrieving a user by his MacAdress
        public async Task<UserData> GetUserDataByMacAsync(string MacAddress)
        {
            var filter = Builders<UserData>.Filter.Eq(u => u.MacAddress, MacAddress);
            return await _collection.Find(filter).FirstOrDefaultAsync().ConfigureAwait(false);
        }

        // Recovering all users
        public async Task<IEnumerable<UserData>> GetAllUserDataAsync()
        {
            return await _collection.Find(_ => true).ToListAsync().ConfigureAwait(false);
        }

        // Updating a user's information
        public async Task<bool> UpdateUserDataAsync(UserData userData)
        {
            if (userData == null) throw new ArgumentNullException(nameof(userData));

            var filter = Builders<UserData>.Filter.Eq(u => u.MacAddress, userData.MacAddress);
            var result = await _collection.ReplaceOneAsync(filter, userData).ConfigureAwait(false);

            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        // Deleting a user by MacAddress
        public async Task<bool> DeleteUserDataByMacAsync(string MacAddress)
        {
            var filter = Builders<UserData>.Filter.Eq(u => u.MacAddress, MacAddress);
            var result = await _collection.DeleteOneAsync(filter).ConfigureAwait(false);

            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }

}
