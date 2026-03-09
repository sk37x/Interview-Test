using Interview_Test.Model;
using Interview_Test.Models;

namespace Interview_Test.Repositories.Interfaces;

public interface IUserRepository
{
    Task<dynamic?> GetUserById(Guid id);

    Task<List<dynamic?>> GetUsers();
    Task<dynamic?> CreateUser();

    Task<dynamic?> CreateUserByModel(CreateUserRequest request);

    Task<dynamic?> DeleteUserById(string id);
}