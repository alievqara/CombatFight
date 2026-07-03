namespace CombatFight.Application.Services;

public interface ILocalizationService
{
    IReadOnlyCollection<string> SupportedLanguages { get; }
    string NormalizeLanguage(string? languageCode);
    string Get(string? languageCode, string key, params object[] arguments);
}