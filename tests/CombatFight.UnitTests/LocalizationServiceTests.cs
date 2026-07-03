using CombatFight.Infrastructure.Localization;
namespace CombatFight.UnitTests;
public sealed class LocalizationServiceTests
{
    [Fact] public void Unknown_language_and_missing_translation_fall_back_safely()
    {
        var text = new JsonLocalizationService();
        Assert.Equal("en", text.NormalizeLanguage("xx"));
        Assert.Equal("Add friend by nickname", text.Get("az", "friends.add"));
        Assert.Equal("[missing:not.real]", text.Get("tr", "not.real"));
        Assert.Equal(10, text.SupportedLanguages.Count);
    }
}
