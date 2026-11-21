using System.Net.Http.Json;

namespace OnlineStore.App.Contacts;

/// <summary>Зовнішній DTO. Це не Customer: запис не створює покупця чи замовлення.</summary>
public sealed record ExternalUser(int Id, string Name, string Email);

public sealed class ExternalContactsClient(HttpClient client)
{
    public Task<ExternalUser?> GetUserAsync(int id, CancellationToken token) =>
        client.GetFromJsonAsync<ExternalUser>($"users/{id}", token);

    public async Task<ExternalUser?[]> GetUsersConcurrentlyAsync(
        IEnumerable<int> ids, CancellationToken token)
    {
        var tasks = ids.Select(id => GetUserAsync(id, token));
        return await Task.WhenAll(tasks);
    }

    public async Task<List<ExternalUser?>> GetUsersSequentiallyAsync(
        IEnumerable<int> ids, CancellationToken token)
    {
        var users = new List<ExternalUser?>();
        foreach (var id in ids)
            users.Add(await GetUserAsync(id, token));
        return users;
    }
}
