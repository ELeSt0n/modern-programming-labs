using System.Text.Encodings.Web;
using System.Text.Json;

namespace OnlineStore.App.Reports;

public sealed class ReportFileStore(bool writeIndented)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = writeIndented,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public async Task SaveAsync(string path, IReadOnlyCollection<OrderReport> reports)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string json = JsonSerializer.Serialize(reports, _options);
        await File.WriteAllTextAsync(path, json);
    }

    public async Task<List<OrderReport>> LoadAsync(string path)
    {
        string json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<List<OrderReport>>(json, _options)
            ?? throw new JsonException("Report file contains null.");
    }
}
