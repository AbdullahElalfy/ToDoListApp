using Microsoft.EntityFrameworkCore;
using ToDoListApp.Entites;


public class AppDbContext : DbContext
{
    // Constructor that accepts DbContextOptions
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Define DbSets for your entities
    public DbSet<ToDoTask> ToDoTasks { get; set; }
}
