using System.Text.Json;
using Theta.Application.Common.Interfaces;

namespace Theta.Infrastructure.Services;

public class AirportCatalog : IAirportCatalog
{
    private static readonly Lazy<HashSet<string>> Codes = new(LoadCodes);

    public bool IsValid(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return Codes.Value.Contains(code.Trim().ToUpperInvariant());
    }

    private static HashSet<string> LoadCodes()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "airports.json");
        if (!File.Exists(path))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        var json = File.ReadAllText(path);
        var airports = JsonSerializer.Deserialize<List<AirportRecord>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<AirportRecord>();
        return new HashSet<string>(
            airports
                .Where(a => !string.IsNullOrWhiteSpace(a.Code))
                .Select(a => a.Code.Trim().ToUpperInvariant()),
            StringComparer.OrdinalIgnoreCase);
    }

    private sealed class AirportRecord
    {
        public string Code { get; set; } = string.Empty;
    }
}
