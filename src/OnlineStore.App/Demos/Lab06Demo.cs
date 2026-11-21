using OnlineStore.Domain;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.Services;

namespace OnlineStore.App.Demos;

internal static class Lab06Demo
{
    public static void Run()
    {
        var paidEvents = 0;
        var service = new OrderService(_ => { });
        service.OrderPaid += (_, _) => paidEvents++;

        var customer = new Customer
        {
            Name = "Anna Kovalenko",
            Email = "anna@example.com",
            Address = new Address("Poltava", "Soborna", "10", "36000")
        };
        var mouse = new Product("Mouse", 650m);
        var keyboard = new Product("Keyboard", 1450m);

        var order = new Order(customer);
        order.AddItem(mouse, 1);
        order.AddItem(keyboard, 1);

        void Print()
        {
            Console.WriteLine($"Order status: {order.Status}");
            Console.WriteLine($"Order items count: {order.Items.Count}");
            Console.WriteLine($"OrderPaid events: {paidEvents}\n");
        }

        void Attempt(string title, Action action)
        {
            Console.WriteLine($"Operation: {title}");
            try
            {
                action();
                Console.WriteLine("Result: success");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error (range): {ex.Message.Split(" (Parameter")[0]}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error (argument): {ex.Message.Split(" (Parameter")[0]}");
            }
            catch (DomainRuleViolationException ex)
            {
                Console.WriteLine($"Error (rule {ex.RuleCode}): {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error (state): {ex.Message}");
            }
            finally
            {
                Print();
            }
        }

        Attempt("AddItem(quantity = -2)", () => order.AddItem(mouse, -2));
        Attempt("new Product(name = \"\")", () => _ = new Product("", 100m));
        Attempt("new Product(price = 0)", () => _ = new Product("Webcam", 0m));
        Attempt("Pay() - correct operation", () => service.Pay(order, new CardPayment("4242")));
        Attempt("Pay() - repeated payment", () => service.Pay(order, new CardPayment("4242")));
        Attempt("AddItem() to paid order", () => order.AddItem(mouse, 1));

        var cancelled = new Order(customer);
        cancelled.AddItem(mouse, 1);
        cancelled.Cancel();
        Attempt("Pay() cancelled order", () => service.Pay(cancelled, new CardPayment("4242")));

        Console.WriteLine("Numeric input (TryParse). Enter quantity:");
        var input = Console.ReadLine();
        Console.WriteLine(int.TryParse(input, out var quantity)
            ? $"Parsed quantity: {quantity}"
            : $"Enter a valid integer (received: '{input}').");
    }
}
