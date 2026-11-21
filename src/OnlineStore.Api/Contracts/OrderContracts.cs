using OnlineStore.Domain;

namespace OnlineStore.Api.Contracts;

public sealed record CreateOrderLineRequest(string ProductName, int Quantity, decimal UnitPrice);

public sealed record CreateOrderRequest(Guid CustomerId, List<CreateOrderLineRequest>? Items);

public sealed record OrderLineResponse(string ProductName, int Quantity, decimal UnitPrice, decimal Total);

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string Status,
    decimal Total,
    IReadOnlyList<OrderLineResponse> Items)
{
    public static OrderResponse From(Order order) => new(
        order.Id,
        order.Customer.Id,
        order.Customer.Name,
        order.Status.ToString(),
        order.Total,
        order.Items
            .Select(i => new OrderLineResponse(i.Product.Name, i.Quantity, i.Product.Price, i.Total))
            .ToList());
}

public sealed record CustomerResponse(Guid Id, string Name, string Email);
