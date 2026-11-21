using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OnlineStore.App.Data;
using OnlineStore.App.Reports;

namespace OnlineStore.App.Demos;

internal static class Lab07Demo
{
    public static async Task RunAsync()
    {
        var configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var config = new ConfigurationBuilder()
            .AddJsonFile(configFile, optional: false)
            .Build();

        string relativePath = config["Storage:FilePath"]
            ?? throw new InvalidOperationException("Storage:FilePath is not configured.");
        string filePath = Path.Combine(AppContext.BaseDirectory, relativePath);
        bool writeIndented = bool.TryParse(config["Storage:WriteIndented"], out var value) && value;

        var store = new ReportFileStore(writeIndented);
        var reports = SeedData.CreateOrders().GetAll().Select(OrderReport.From).ToList();

        await store.SaveAsync(filePath, reports);
        Console.WriteLine($"Config path: {relativePath}, WriteIndented: {writeIndented}");
        Console.WriteLine($"Saved {reports.Count} records, file size: {new FileInfo(filePath).Length} bytes");

        Console.WriteLine("\nFirst lines of the JSON file:");
        foreach (var line in (await File.ReadAllLinesAsync(filePath)).Take(8))
            Console.WriteLine(line);

        var restored = await TryLoadAsync(store, filePath);
        if (restored is not null)
        {
            Console.WriteLine("\nRestored from JSON (first 5):");
            foreach (var r in restored.Take(5))
                Console.WriteLine(
                    $"{r.OrderId.ToString()[..8]} | {r.CustomerName,-16} | {r.Total,9:F2} | {r.Status,-9} | items: {r.ItemsCount}");

            Console.WriteLine($"\nOrders count: {restored.Count}");
            Console.WriteLine($"Total amount: {restored.Sum(r => r.Total):F2}");
        }

        Console.WriteLine("\nError handling:");
        var missing = Path.Combine(Path.GetDirectoryName(filePath)!, "missing.json");
        await TryLoadAsync(store, missing);

        var broken = Path.Combine(Path.GetDirectoryName(filePath)!, "broken.json");
        await File.WriteAllTextAsync(broken, "[ { \"orderId\": ");
        await TryLoadAsync(store, broken);

        Console.WriteLine("Program finished without crash.");
    }

    private static async Task<List<OrderReport>?> TryLoadAsync(ReportFileStore store, string path)
    {
        try
        {
            return await store.LoadAsync(path);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"File not found: {Path.GetFileName(path)}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Invalid JSON in {Path.GetFileName(path)}: {ex.Message.Split('.')[0]}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"No access to file: {Path.GetFileName(path)}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"File error: {ex.Message}");
        }

        return null;
    }
}
