using Microsoft.EntityFrameworkCore;

namespace Geomancer.Web.Data;

public sealed class GeomancerDbContext(DbContextOptions<GeomancerDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<ArticleCategory> ArticleCategories => Set<ArticleCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(120);
            entity.Property(x => x.Summary).HasMaxLength(500);
            entity.Property(x => x.CategoryName).HasMaxLength(40);
            entity.Property(x => x.ImageKind).HasMaxLength(40);
        });

        modelBuilder.Entity<ArticleCategory>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(40);
        });
    }
}
