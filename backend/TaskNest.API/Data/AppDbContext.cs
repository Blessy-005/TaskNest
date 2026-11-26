using Microsoft.EntityFrameworkCore;
using TaskNest.API.Models;

namespace TaskNest.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
