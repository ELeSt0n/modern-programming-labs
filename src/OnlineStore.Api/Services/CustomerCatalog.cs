using OnlineStore.Domain;

namespace OnlineStore.Api.Services;

/// <summary>Навчальний довідник покупців із фіксованими ідентифікаторами.</summary>
public sealed class CustomerCatalog
{
    private readonly Dictionary<Guid, Customer> _customers = new[]
    {
        New("11111111-1111-1111-1111-111111111111", "Anna Kovalenko", "anna@example.com", "Poltava"),
        New("22222222-2222-2222-2222-222222222222", "Bohdan Shevchuk", "bohdan@example.com", "Kyiv")
    }.ToDictionary(c => c.Id);

    public IReadOnlyCollection<Customer> GetAll() => _customers.Values;

    public Customer? Find(Guid id) => _customers.GetValueOrDefault(id);

    private static Customer New(string id, string name, string email, string city) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        Email = email,
        Address = new Address(city, "Central", "1", "00000")
    };
}
