namespace OnlineStore.Domain.Application;

/// <summary>Абстракція зовнішньої залежності (DIP): сервіс не знає, куди йде повідомлення.</summary>
public interface INotificationService
{
    void Notify(string recipient, string message);
}

public sealed class ConsoleNotificationService : INotificationService
{
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"[Console notification] to {recipient}: {message}");
}

public sealed class InMemoryNotificationService : INotificationService
{
    private readonly List<string> _messages = [];

    public IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public void Notify(string recipient, string message) =>
        _messages.Add($"{recipient}: {message}");
}
