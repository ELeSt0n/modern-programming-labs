using Microsoft.Extensions.Logging.Abstractions;
using OnlineStore.Domain;
using OnlineStore.Domain.Application;
using OnlineStore.Domain.Payments;

namespace OnlineStore.Tests;

public class OrderApplicationServiceTests
{
    private static Order NewOrder()
    {
        var customer = new Customer
        {
            Name = "Test Customer",
            Email = "test@example.com",
            Address = new Address("Poltava", "Soborna", "10", "36000")
        };
        var order = new Order(customer);
        order.AddItem(new Product("Mouse", 650m), 1);
        return order;
    }

    [Fact]
    public void PayOrder_WhenSuccessful_SendsOneNotification()
    {
        var notifications = new InMemoryNotificationService();
        var service = new OrderApplicationService(
            notifications, NullLogger<OrderApplicationService>.Instance);
        var order = NewOrder();

        service.PayOrder(order, new CardPayment("4242"));

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Single(notifications.Messages);
    }

    [Fact]
    public void PayOrder_WhenCancelled_ThrowsAndSendsNoNotification()
    {
        var notifications = new InMemoryNotificationService();
        var service = new OrderApplicationService(
            notifications, NullLogger<OrderApplicationService>.Instance);
        var order = NewOrder();
        order.Cancel();

        Assert.Throws<InvalidOperationException>(
            () => service.PayOrder(order, new CardPayment("4242")));

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Empty(notifications.Messages);
    }
}
