using OnlineStore.Domain;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.Services;

namespace OnlineStore.Tests;

public class OrderTests
{
    private static Customer NewCustomer() => new()
    {
        Name = "Test Customer",
        Email = "test@example.com",
        Address = new Address("Poltava", "Soborna", "10", "36000")
    };

    private static Order NewOrderWithItem()
    {
        var order = new Order(NewCustomer());
        order.AddItem(new Product("Mouse", 650m), 1);
        return order;
    }

    [Fact]
    public void Total_WithTwoProducts_ReturnsSumOfLines()
    {
        // Arrange
        var order = new Order(NewCustomer());

        // Act
        order.AddItem(new Product("Mouse", 650m), 2);
        order.AddItem(new Product("Keyboard", 1450m), 1);

        // Assert
        Assert.Equal(2750m, order.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WithInvalidQuantity_ThrowsAndKeepsItems(int quantity)
    {
        var order = NewOrderWithItem();
        var product = new Product("Keyboard", 1450m);

        Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(product, quantity));

        Assert.Single(order.Items);
        Assert.Equal(650m, order.Total);
    }

    [Fact]
    public void Pay_WhenCreated_ChangesStatusToPaid()
    {
        var order = NewOrderWithItem();

        order.Pay(new CardPayment("4242"));

        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void Pay_WhenAlreadyPaid_ThrowsAndKeepsStatus()
    {
        var order = NewOrderWithItem();
        order.Pay(new CardPayment("4242"));

        var exception = Assert.Throws<DomainRuleViolationException>(
            () => order.Pay(new BankTransferPayment("INV-1")));

        Assert.Equal("ORDER_ALREADY_PAID", exception.RuleCode);
        Assert.Equal(OrderStatus.Paid, order.Status);
    }

    [Fact]
    public void OrderPaid_IsRaisedAfterSuccess_AndNotAfterFailure()
    {
        var service = new OrderService(_ => { });
        var order = NewOrderWithItem();
        var eventCount = 0;
        service.OrderPaid += (_, _) => eventCount++;

        service.Pay(order, new CardPayment("4242"));
        Assert.Equal(1, eventCount);

        Assert.Throws<DomainRuleViolationException>(
            () => service.Pay(order, new CardPayment("4242")));
        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void OrderPaid_IsHandledByTwoSubscribers()
    {
        var service = new OrderService(_ => { });
        var calls = new List<string>();
        service.OrderPaid += (_, _) => calls.Add("notification");
        service.OrderPaid += (_, _) => calls.Add("logging");

        service.Pay(NewOrderWithItem(), new CardPayment("4242"));

        Assert.Equal(["notification", "logging"], calls);
    }

    [Fact]
    public void Pay_WhenPaymentFails_KeepsStatusAndRaisesNoEvent()
    {
        var service = new OrderService(_ => { });
        var order = NewOrderWithItem();
        var eventCount = 0;
        service.OrderPaid += (_, _) => eventCount++;

        Assert.Throws<InvalidOperationException>(
            () => service.Pay(order, new FailingPaymentMethod()));

        Assert.Equal(OrderStatus.Created, order.Status);
        Assert.Equal(0, eventCount);
    }

    /// <summary>Fake-реалізація: імітує відмову платіжної системи.</summary>
    private sealed class FailingPaymentMethod : IPaymentMethod
    {
        public string Name => "Failing fake";

        public string Pay(decimal amount) =>
            throw new InvalidOperationException("Payment gateway rejected the operation.");
    }
}
