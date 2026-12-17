using Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence;

/// <summary>
/// The Entity Framework mapping. Everything the database cares about lives here,
/// so the domain entities stay plain classes with no attributes.
/// </summary>
public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<Product>(product =>
        {
            product.Property(p => p.Sku).IsRequired().HasMaxLength(40);
            product.Property(p => p.Name).IsRequired().HasMaxLength(100);
            product.Property(p => p.Category).IsRequired().HasMaxLength(60);

            // SQLite ignores the precision, but writing it down keeps the intent
            // and makes the switch to Postgres a one-line change.
            product.Property(p => p.Price).HasPrecision(18, 2);

            // The unique index is the last line of defence: even if two requests
            // race past the "SKU is free" check, the database refuses the second.
            product.HasIndex(p => p.Sku).IsUnique();
            product.HasIndex(p => p.Category);
        });
    }
}
