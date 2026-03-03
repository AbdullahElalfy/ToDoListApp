using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDoListApp.Entites;


public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplictionUser>(options)
{


    // Define DbSets for your entities
    public DbSet<ToDoTask> ToDoTasks { get; set; }



}
