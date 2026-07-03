using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class ChatKeyboard
{
    public static ReplyKeyboardMarkup Get() => new(new[] { new KeyboardButton[] { "🚪 Leave Global Chat" } })
    { ResizeKeyboard = true, IsPersistent = true };
}
