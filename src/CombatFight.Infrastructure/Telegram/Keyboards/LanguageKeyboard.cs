using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class LanguageKeyboard
{
    public static ReplyKeyboardMarkup Get() => new(new[]
    {
        new KeyboardButton[] { "🇦🇿 Azərbaycanca", "🇹🇷 Türkçe", "🇬🇧 English" }
    }) { ResizeKeyboard = true, IsPersistent = true };
}
