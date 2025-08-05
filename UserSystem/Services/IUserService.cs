using UserSystem.DTOs;
using UserSystem.Entities;

namespace UserSystem.Services;

public interface IUserService
{
    ValueTask<IQueryable<User>> GetAllUsers();
    ValueTask<User> GetUserById(int id);
    ValueTask<User> AddUser(UserDto user);
    ValueTask<User> UpdateUser(int id,UserDto user);
    ValueTask<User> DeleteUser(int id);
}