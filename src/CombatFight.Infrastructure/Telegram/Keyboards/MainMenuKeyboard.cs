using CombatFight.Application.Services;
using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class MainMenuKeyboard
{
    private static ILocalizationService? _localization;
    public static void Configure(ILocalizationService localization) => _localization = localization;
    public static ReplyKeyboardMarkup Get(string language = "en")
    {
        string T(string key) => _localization?.Get(language, key) ?? $"[missing:{key}]";
        return new ReplyKeyboardMarkup(new[]
        {
            new KeyboardButton[] { T("menu.arena"), T("menu.profile") },
            new KeyboardButton[] { T("menu.inventory"), T("menu.equipment") },
            new KeyboardButton[] { T("menu.shop"), T("menu.premium") },
            new KeyboardButton[] { T("menu.rankings"), T("menu.quests") },
            new KeyboardButton[] { T("menu.clan"), T("menu.chat") },
            new KeyboardButton[] { T("menu.friends") },
            new KeyboardButton[] { T("menu.pets"), T("menu.mounts") },
            new KeyboardButton[] { T("menu.rewards"), T("menu.language") },
            new KeyboardButton[] { T("menu.settings"), T("menu.help") }
        }) { ResizeKeyboard = true, IsPersistent = true };
    }
}