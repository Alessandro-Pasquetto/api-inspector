
using api_inspector.Models;
using Microsoft.EntityFrameworkCore;

namespace api_inspector.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<RequestHistory> RequestHistory => Set<RequestHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RequestHistory>()
            .ToTable("request_history");
    }
}
