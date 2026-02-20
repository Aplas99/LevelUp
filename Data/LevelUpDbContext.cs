using LevelUp.Models;
using Microsoft.EntityFrameworkCore;

namespace LevelUp.Data;

public class LevelUpDbContext(DbContextOptions<LevelUpDbContext> options) : DbContext(options)
{
    public DbSet<TodoTask> TodoTasks => Set<TodoTask>();
}
