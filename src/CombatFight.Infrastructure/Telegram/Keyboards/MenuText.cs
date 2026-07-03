using CombatFight.Application.Services;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class MenuText
{
    private static ILocalizationService? _localization;
    private static readonly IReadOnlyDictionary<MenuCommand, string> Keys = new Dictionary<MenuCommand, string>
    {
        [MenuCommand.Arena]="menu.arena", [MenuCommand.Profile]="menu.profile", [MenuCommand.Inventory]="menu.inventory",
        [MenuCommand.Equipment]="menu.equipment", [MenuCommand.Shop]="menu.shop", [MenuCommand.Premium]="menu.premium",
        [MenuCommand.Rankings]="menu.rankings", [MenuCommand.Quests]="menu.quests", [MenuCommand.Clan]="menu.clan",
        [MenuCommand.GlobalChat]="menu.chat", [MenuCommand.Friends]="menu.friends", [MenuCommand.Pets]="menu.pets",
        [MenuCommand.Mounts]="menu.mounts", [MenuCommand.Rewards]="menu.rewards", [MenuCommand.Language]="menu.language",
        [MenuCommand.Settings]="menu.settings", [MenuCommand.Help]="menu.help"
    };
    public static void Configure(ILocalizationService localization) => _localization = localization;
    public static MenuCommand Resolve(string text)
    {
        if (_localization is null) return MenuCommand.Unknown;
        foreach (var language in _localization.SupportedLanguages)
            foreach (var entry in Keys)
                if (string.Equals(text, _localization.Get(language, entry.Value), StringComparison.Ordinal)) return entry.Key;
        return MenuCommand.Unknown;
    }
}