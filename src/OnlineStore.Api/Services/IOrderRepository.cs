using System.Collections.Concurrent;
using OnlineStore.Domain;

namespace OnlineStore.Api.Services;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetAllAsync(OrderStatus? status, CancellationToken token);
    Task<Order?> GetAsync(Guid id, CancellationToken token);
    Task AddAsync(Order order, CancellationToken token);
    Task UpdateStatusAsync(Order order, CancellationToken token);
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public Task<IReadOnlyList<Order>> GetAllAsync(OrderStatus? status, CancellationToken token)
    {
        IReadOnlyList<Order> result = _orders.Values
            .Where(o => status is null || o.Status == status)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<Order?> GetAsync(Guid id, CancellationToken token) =>
        Task.FromResult(_orders.GetValueOrDefault(id));

    public Task AddAsync(Order order, CancellationToken token)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateStatusAsync(Order order, CancellationToken token) => Task.CompletedTask;
}
