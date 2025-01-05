using Epitech.TSec901.Stg1.Domain;

namespace Epitech.TSec901.Stg1.Repositories
{
    public interface IUserDataRepository
    {
        // Create
        Task CreateUserDataAsync(UserData userData);

        // Read
        Task<UserData> GetUserDataByIdAsync(string id);
        Task<IEnumerable<UserData>> GetAllUserDataAsync();

        // Update
        Task<bool> UpdateUserDataAsync(UserData userData);

        // Delete
        Task<bool> DeleteUserDataByIdAsync(string id);
    }
}
