using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OnlineStore.App.Contacts;

namespace OnlineStore.App.Demos;

internal static class Lab08Demo
{
    private static readonly int[] UserIds = [1, 2, 3];

    public static async Task RunAsync()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();
        string baseUrl = config["ExternalApi:BaseUrl"]
            ?? throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");

        using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        var contacts = new ExternalContactsClient(http);

        Console.WriteLine("Контакти покупців");
        Console.WriteLine("Loading external contacts...");
        await SafeAsync(async () =>
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var stopwatch = Stopwatch.StartNew();
            var users = await contacts.GetUsersConcurrentlyAsync(UserIds, cts.Token);
            stopwatch.Stop();

            Console.WriteLine($"Received: {users.Count(u => u is not null)}");
            foreach (var user in users.OfType<ExternalUser>())
                Console.WriteLine($"{user.Id} | {user.Name} | {user.Email}");
            Console.WriteLine($"Task.WhenAll: {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();
            await contacts.GetUsersSequentiallyAsync(UserIds, cts.Token);
            stopwatch.Stop();
            Console.WriteLine($"Sequential:   {stopwatch.ElapsedMilliseconds} ms");
        });

        Console.WriteLine("\nError scenario: non-existent server");
        using var badHttp = new HttpClient { BaseAddress = new Uri("https://server-does-not-exist.invalid/") };
        await SafeAsync(async () =>
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await new ExternalContactsClient(badHttp).GetUserAsync(1, cts.Token);
        });

        Console.WriteLine("\nError scenario: HTTP 404");
        await SafeAsync(async () =>
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await contacts.GetUserAsync(9999, cts.Token);
        });

        Console.WriteLine("\nError scenario: cancelled request");
        await SafeAsync(async () =>
        {
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();
            await contacts.GetUserAsync(1, cts.Token);
        });

        Console.WriteLine("\nProgram finished without crash.");
    }

    private static async Task SafeAsync(Func<Task> operation)
    {
        try
        {
            await operation();
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Request was cancelled or timed out.");
        }
        catch (HttpRequestException ex) when (ex.StatusCode is not null)
        {
            Console.WriteLine($"Server returned HTTP {(int)ex.StatusCode}.");
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("Network error: server is unavailable.");
        }
        catch (JsonException)
        {
            Console.WriteLine("Server returned invalid JSON.");
        }
    }
}
