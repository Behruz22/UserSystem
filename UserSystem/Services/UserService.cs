using UserSystem.DTOs;
using UserSystem.Entities;
using UserSystem.Repositories;

namespace UserSystem.Services;

public class UserService(IUserRepository _repository) : IUserService
{
    public async ValueTask<IQueryable<User>> GetAllUsers() =>
         await _repository.SelectAllUsers();

    public async ValueTask<User> GetUserById(int id) =>
         await _repository.SelectUserById(id);

    public async ValueTask<User> AddUser(UserDto user) =>
        await _repository.InsertUser(new User
        {
            Age = user.Age,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber
        });

    public async ValueTask<User> UpdateUser(int id, UserDto user) =>
        await _repository.UpdateUser(new User
        {
            Id = id,
            Age = user.Age,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber
        });

    public async ValueTask<User> DeleteUser(int id) =>
        await _repository.DeleteUser(id);
}