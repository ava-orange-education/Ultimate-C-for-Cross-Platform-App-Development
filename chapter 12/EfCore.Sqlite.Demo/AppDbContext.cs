using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EfCore.Sqlite.Demo;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // SQLite file will be created in the app folder
        options.UseSqlite("Data Source=ef-demo.db");

        // Optional: log SQL to console while learning
        options.EnableSensitiveDataLogging();
        options.LogTo(Console.WriteLine);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all IEntityTypeConfiguration<> implementations in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // If your mappings live in another assembly, point to it explicitly:
        // modelBuilder.ApplyConfigurationsFromAssembly(typeof(YourMappingMarkerType).Assembly);
    }
}