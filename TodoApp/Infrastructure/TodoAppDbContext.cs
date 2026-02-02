using Microsoft.EntityFrameworkCore;

namespace TodoApp.Infrastructure;

public sealed class TodoAppDbContext(DbContextOptions<TodoAppDbContext> options) : DbContext(options)
{
    public DbSet<Domain.Task> Tasks => Set<Domain.Task>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoAppDbContext).Assembly);
    }
}
