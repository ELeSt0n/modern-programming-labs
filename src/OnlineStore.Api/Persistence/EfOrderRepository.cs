using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Services;
using OnlineStore.Domain;

namespace OnlineStore.Api.Persistence;

public sealed class EfOrderRepository(StoreDbContext db, CustomerCatalog customers) : IOrderRepository
{
    public async Task<IReadOnlyList<Order>> GetAllAsync(OrderStatus? status, CancellationToken token)
    {
        var query = db.Orders.AsNoTracking().Include(x => x.Lines).AsQueryable();
        if (status is not null)
        {
            var statusName = status.Value.ToString();
            query = query.Where(x => x.Status == statusName);
        }

        var rows = await query.OrderBy(x => x.CreatedAtUtc).ToListAsync(token);
        return rows.Select(ToDomain).ToList();
    }

    public async Task<Order?> GetAsync(Guid id, CancellationToken token)
    {
        var row = await db.Orders
            .AsNoTracking()
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == id, token);
        return row is null ? null : ToDomain(row);
    }

    public async Task AddAsync(Order order, CancellationToken token)
    {
        db.Orders.Add(new OrderRow
        {
            Id = order.Id,
            CustomerId = order.Customer.Id,
            Status = order.Status.ToString(),
            CreatedAtUtc = DateTime.UtcNow,
            Lines = order.Items.Select(item => new OrderLineRow
            {
                Id = Guid.NewGuid(),
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            }).ToList()
        });
        await db.SaveChangesAsync(token);
    }

    public async Task UpdateStatusAsync(Order order, CancellationToken token)
    {
        var row = await db.Orders.FirstAsync(x => x.Id == order.Id, token);
        row.Status = order.Status.ToString();
        await db.SaveChangesAsync(token);
    }

    private Order ToDomain(OrderRow row)
    {
        var customer = customers.Find(row.CustomerId)
            ?? throw new InvalidDataException($"Customer {row.CustomerId} is missing in catalog.");
        var status = Enum.Parse<OrderStatus>(row.Status);
        var items = row.Lines.Select(line => (new Product(line.ProductName, line.UnitPrice), line.Quantity));
        return Order.Restore(row.Id, customer, items, status);
    }
}
