using Microsoft.EntityFrameworkCore;

namespace TODOAPI;

public class TodoDb : DbContext
{
    public TodoDb(DbContextOptions<TodoDb> options) : base(options)
    {
    }
    public DbSet<ToDoItem> TODOs { get; set; }
    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.Entity<TODO>().HasKey(t => t.Id);
    //    modelBuilder.Entity<TODO>().Property(t => t.Title).IsRequired().HasMaxLength(100);
    //    modelBuilder.Entity<TODO>().Property(t => t.Description).HasMaxLength(500);
    //    modelBuilder.Entity<TODO>().Property(t => t.IsCompleted).IsRequired();
    //}
}
