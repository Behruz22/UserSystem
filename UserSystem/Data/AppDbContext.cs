using Microsoft.EntityFrameworkCore;
using UserSystem.Entities;

namespace UserSystem.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}