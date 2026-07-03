using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public static class StartHandler
{
    public static async Task HandleAsync(
        ITelegramBotClient botClient,
        Message message,
        CancellationToken cancellationToken)
    {
        var text =
"""
🔥 Welcome to CombatFight 🔥

Build your fighter.
Enter the arena.
Become legendary.
""";

        await botClient.SendMessage(
            message.Chat.Id,
            text,
            replyMarkup: MainMenuKeyboard.Get(),
            cancellationToken: cancellationToken);
    }
}