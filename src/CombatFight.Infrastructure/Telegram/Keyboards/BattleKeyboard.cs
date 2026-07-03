using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class BattleKeyboard
{
    public static ReplyKeyboardMarkup Get() => new(new[]
    {
        new KeyboardButton[] { "🎯 Head", "🎯 Body", "🎯 Legs" },
        new KeyboardButton[] { "🛡 Head", "🛡 Body", "🛡 Legs" },
        new KeyboardButton[] { "✅ Submit Round", "🧪 Potion" },
        new KeyboardButton[] { "🏃 Escape" }
    }) { ResizeKeyboard = true, IsPersistent = true };
}
