using Microsoft.EntityFrameworkCore;
using UserSystem.Data;
using UserSystem.Entities;
using UserSystem.Repositories;

namespace UserSystem.Repositories;

public class UserRepository(AppDbContext _context) : IUserRepository
{
    public async ValueTask<IQueryable<User>> SelectAllUsers()
    {
        var users =  _context.Users;
        return users;
    }

    public async ValueTask<User> SelectUserById(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        return user;
    }

    public async ValueTask<User> InsertUser(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async ValueTask<User> UpdateUser(User user)
    {
        var newUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);
        
        newUser.FullName = user.FullName;
        newUser.Age = user.Age;
        newUser.PhoneNumber = user.PhoneNumber;
        
        await _context.SaveChangesAsync();
        return newUser;
    }

    public async ValueTask<User> DeleteUser(int id)
    {
        var newUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
        _context.Users.Remove(newUser);
        await _context.SaveChangesAsync();
        
        return newUser;
    }
}