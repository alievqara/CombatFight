using Telegram.Bot.Types.ReplyMarkups;

namespace CombatFight.Infrastructure.Telegram.Keyboards;

public static class AvatarKeyboard
{
    public static ReplyKeyboardMarkup Get() => new(new[]
    {
        new KeyboardButton[] { "🐺 Wolf", "🦁 Lion" },
        new KeyboardButton[] { "🐻 Bear", "🦅 Eagle" },
        new KeyboardButton[] { "🐉 Dragon" }
    })
    {
        ResizeKeyboard = true,
        IsPersistent = true
    };
}
