using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using CombatFight.Application.Services;

namespace CombatFight.Infrastructure.Localization;

public sealed class JsonLocalizationService : ILocalizationService
{
    private static readonly string[] Languages = ["en", "az", "tr", "ru", "uk", "tg", "ky", "kk", "uz", "ka"];
    private readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> _resources = new();
    public IReadOnlyCollection<string> SupportedLanguages => Languages;

    public JsonLocalizationService()
    {
        foreach (var language in Languages) _resources[language] = Load(language);
    }

    public string NormalizeLanguage(string? languageCode)
    {
        var value = languageCode?.Trim().ToLowerInvariant();
        return value is not null && Languages.Contains(value) ? value : "en";
    }

    public string Get(string? languageCode, string key, params object[] arguments)
    {
        var language = NormalizeLanguage(languageCode);
        var value = Find(language, key) ?? Find("en", key) ?? $"[missing:{key}]";
        if (arguments.Length == 0) return value;
        try { return string.Format(CultureInfo.InvariantCulture, value, arguments); }
        catch (FormatException) { return value; }
    }

    private string? Find(string language, string key) =>
        _resources.TryGetValue(language, out var resource) && resource.TryGetValue(key, out var value) ? value : null;

    private static IReadOnlyDictionary<string, string> Load(string language)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Localization", $"{language}.json");
        if (!File.Exists(path)) return new Dictionary<string, string>();
        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? new Dictionary<string, string>();
    }
}