using OnlineStore.Api.Contracts;
using OnlineStore.Domain;
using OnlineStore.Domain.Application;
using OnlineStore.Domain.Payments;

namespace OnlineStore.Api.Services;

/// <summary>Конфлікт запиту з поточним станом ресурсу (HTTP 409).</summary>
public sealed class StateConflictException(string message, Exception inner)
    : Exception(message, inner);

public sealed class OrderApiService(
    IOrderRepository repository,
    CustomerCatalog customers,
    OrderApplicationService payments)
{
    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(OrderStatus? status, CancellationToken token)
    {
        var orders = await repository.GetAllAsync(status, token);
        return orders.Select(OrderResponse.From).ToList();
    }

    public async Task<OrderResponse?> GetAsync(Guid id, CancellationToken token)
    {
        var order = await repository.GetAsync(id, token);
        return order is null ? null : OrderResponse.From(order);
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken token)
    {
        var customer = customers.Find(request.CustomerId)
            ?? throw new ArgumentException("Unknown customer.", nameof(request.CustomerId));
        if (request.Items is not { Count: > 0 })
            throw new ArgumentException("Order must contain at least one item.", nameof(request.Items));

        var order = new Order(customer);
        foreach (var line in request.Items)
            order.AddItem(new Product(line.ProductName, line.UnitPrice), line.Quantity);

        await repository.AddAsync(order, token);
        return OrderResponse.From(order);
    }

    public async Task<OrderResponse?> PayAsync(Guid id, string? method, CancellationToken token)
    {
        IPaymentMethod paymentMethod = (method ?? "card").ToLowerInvariant() switch
        {
            "card" => new CardPayment("4242"),
            "bank" => new BankTransferPayment($"INV-{id.ToString()[..8]}"),
            _ => throw new ArgumentException("Payment method must be 'card' or 'bank'.", nameof(method))
        };

        var order = await repository.GetAsync(id, token);
        if (order is null)
            return null;

        try
        {
            payments.PayOrder(order, paymentMethod);
        }
        catch (InvalidOperationException ex)
        {
            throw new StateConflictException(ex.Message, ex);
        }

        await repository.UpdateStatusAsync(order, token);
        return OrderResponse.From(order);
    }
}
