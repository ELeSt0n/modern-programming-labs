using Microsoft.EntityFrameworkCore;

namespace OnlineStore.Api.Persistence;

public sealed class OrderRow
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    public List<OrderLineRow> Lines { get; set; } = [];
}

public sealed class OrderLineRow
{
    public Guid Id { get; set; }
    public Guid OrderRowId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<OrderRow> Orders => Set<OrderRow>();
    public DbSet<OrderLineRow> OrderLines => Set<OrderLineRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRow>(order =>
        {
            order.ToTable("Orders");
            order.Property(x => x.Status).HasMaxLength(20).IsRequired();
            order.HasIndex(x => x.Status);
            order.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.OrderRowId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderLineRow>(line =>
        {
            line.ToTable("OrderLines");
            line.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
        });
    }
}
