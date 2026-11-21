using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OnlineStore.Domain;
using OnlineStore.Domain.Application;
using OnlineStore.Domain.Payments;

namespace OnlineStore.App.Demos;

internal static class Lab10Demo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Scenario 1: ConsoleNotificationService ===");
        using (var host = BuildHost(services =>
                   services.AddSingleton<INotificationService, ConsoleNotificationService>()))
        {
            var service = host.Services.GetRequiredService<OrderApplicationService>();

            var order = NewOrder();
            service.PayOrder(order, new CardPayment("4242"));
            await Task.Delay(100);

            var cancelled = NewOrder();
            cancelled.Cancel();
            try
            {
                service.PayOrder(cancelled, new CardPayment("4242"));
            }
            catch (InvalidOperationException ex)
            {
                await Task.Delay(100);
                Console.WriteLine($"Handled in UI: {ex.Message}. Status: {cancelled.Status}");
            }
        }

        Console.WriteLine("\n=== Scenario 2: InMemoryNotificationService (service code unchanged) ===");
        using (var host = BuildHost(services =>
                   services.AddSingleton<INotificationService, InMemoryNotificationService>()))
        {
            var service = host.Services.GetRequiredService<OrderApplicationService>();
            service.PayOrder(NewOrder(), new BankTransferPayment("INV-2026-010"));
            await Task.Delay(100);

            var memory = (InMemoryNotificationService)host.Services.GetRequiredService<INotificationService>();
            Console.WriteLine($"Messages stored in memory: {memory.Messages.Count}");
            Console.WriteLine(memory.Messages[0]);
        }
    }

    // Composition root: тут вирішується, які реалізації використовує застосунок.
    private static IHost BuildHost(Action<IServiceCollection> registerNotifier)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Logging.AddSimpleConsole(options =>
        {
            options.SingleLine = true;
            options.TimestampFormat = "HH:mm:ss ";
        });
        builder.Logging.AddFilter("Microsoft", LogLevel.Warning);

        registerNotifier(builder.Services);
        builder.Services.AddTransient<OrderApplicationService>();
        return builder.Build();
    }

    private static Order NewOrder()
    {
        var customer = new Customer
        {
            Name = "Anna Kovalenko",
            Email = "anna@example.com",
            Address = new Address("Poltava", "Soborna", "10", "36000")
        };
        var order = new Order(customer);
        order.AddItem(new Product("Keyboard", 1450m), 1);
        return order;
    }
}
