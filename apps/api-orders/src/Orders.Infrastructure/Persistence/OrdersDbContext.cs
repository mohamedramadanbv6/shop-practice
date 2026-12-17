using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Orders.Domain;

namespace Orders.Infrastructure.Persistence;

/// <summary>
/// The Entity Framework mapping. Everything the database cares about lives here,
/// so the domain entities stay plain classes with no attributes.
/// </summary>
public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<Order>(order =>
        {
            order.Property(o => o.CustomerName).IsRequired().HasMaxLength(100);
            order.Property(o => o.ProductSku).IsRequired().HasMaxLength(40);

            // SQLite ignores the precision, but writing it down keeps the intent
            // and makes the switch to Postgres a one-line change.
            order.Property(o => o.UnitPrice).HasPrecision(18, 2);

            order.HasIndex(o => o.CustomerName);
            order.HasIndex(o => o.CreatedAt);

            // SQLite has no date/time type: it stores the value as text and hands
            // it back with Kind.Unspecified. Without this converter, converting a
            // stored value to DateTimeOffset would assume the host's local offset
            // and shift every time by the server's timezone.
            var utc = new ValueConverter<DateTime, DateTime>(
                toDatabase => toDatabase.ToUniversalTime(),
                fromDatabase => DateTime.SpecifyKind(fromDatabase, DateTimeKind.Utc));

            order.Property(o => o.CreatedAt).HasConversion(utc);
        });
    }
}
