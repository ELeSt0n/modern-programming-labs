using Microsoft.Extensions.Logging;
using OnlineStore.Domain.Payments;

namespace OnlineStore.Domain.Application;

/// <summary>
/// SRP: координує сценарій оплати. Правила оплати залишаються в Order.
/// </summary>
public sealed class OrderApplicationService(
    INotificationService notifications,
    ILogger<OrderApplicationService> logger)
{
    public string PayOrder(Order order, IPaymentMethod paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(order);

        logger.LogInformation("Paying order {OrderId} with {PaymentMethod}", order.Id, paymentMethod?.Name);

        string receipt;
        try
        {
            receipt = order.Pay(paymentMethod!);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning("Payment rejected for order {OrderId} in status {Status}: {Reason}",
                order.Id, order.Status, ex.Message);
            throw;
        }

        notifications.Notify(order.Customer.Email, $"Order is paid, total {order.Total:F2} UAH.");
        logger.LogInformation("Order {OrderId} paid, total {Total}", order.Id, order.Total);
        return receipt;
    }
}
