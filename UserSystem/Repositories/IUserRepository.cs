using UserSystem.Entities;

namespace UserSystem.Repositories;

public interface IUserRepository
{
    ValueTask<IQueryable<User>> SelectAllUsers();
    ValueTask<User> SelectUserById(int id);
    ValueTask<User> InsertUser(User user);
    ValueTask<User> UpdateUser(User user);
    ValueTask<User> DeleteUser(int id);
}