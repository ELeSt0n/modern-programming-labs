using OnlineStore.Domain;

namespace OnlineStore.App.Reports;

/// <summary>DTO для експорту: містить лише дані звіту, без бізнес-правил.</summary>
public sealed record OrderReport(
    Guid OrderId,
    string CustomerName,
    decimal Total,
    string Status,
    int ItemsCount)
{
    public static OrderReport From(Order order) => new(
        order.Id,
        order.Customer.Name,
        order.Total,
        order.Status.ToString(),
        order.Items.Count);
}
