namespace OnlineStore.Domain;

public sealed class Customer
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name
    {
        get;
        init => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Customer name is required.", nameof(Name))
            : value.Trim();
    }

    public required string Email
    {
        get;
        init => field = string.IsNullOrWhiteSpace(value) || !value.Contains('@')
            ? throw new ArgumentException("Valid email is required.", nameof(Email))
            : value.Trim();
    }

    public required Address Address { get; init; }
    public string? PhoneNumber { get; init; }
}
