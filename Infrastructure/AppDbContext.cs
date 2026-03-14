using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Agency> Agencies => Set<Agency>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agency>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).HasMaxLength(256);
            e.Property(a => a.CreatedAt).HasDefaultValueSql("now() at time zone 'utc'");
        });

        modelBuilder.Entity<Article>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Title).HasMaxLength(256);
            e.Property(a => a.Body).HasMaxLength(50_000);
            e.Property(a => a.PublishedAt).HasDefaultValueSql("now() at time zone 'utc'");
            e.HasIndex(a => a.AgencyId);
            e.HasIndex(a => a.PublishedAt);
            e.HasOne<Agency>().WithMany().HasForeignKey(a => a.AgencyId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}