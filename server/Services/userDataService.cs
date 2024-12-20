using Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Services;

public class UserDataService
{
    private readonly IMongoCollection<UserData> _userDataCollection;

    public UserDataService(
        IOptions<UserDataDatabaseSettings> bookStoreDatabaseSettings)
    {
        var mongoClient = new MongoClient(
            bookStoreDatabaseSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
            bookStoreDatabaseSettings.Value.DatabaseName);

        _userDataCollection = mongoDatabase.GetCollection<UserData>(
            bookStoreDatabaseSettings.Value.BooksCollectionName);
    }

    public async Task<List<UserData>> GetAsync() =>
        await _userDataCollection.Find(_ => true).ToListAsync();

    public async Task<UserData?> GetAsync(string id) =>
        await _userDataCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(UserData newUserData) =>
        await _userDataCollection.InsertOneAsync(newUserData);

    public async Task UpdateAsync(string id, UserData updatedBook) =>
        await _userDataCollection.ReplaceOneAsync(x => x.Id == id, updatedBook);

    public async Task RemoveAsync(string id) =>
        await _userDataCollection.DeleteOneAsync(x => x.Id == id);
}