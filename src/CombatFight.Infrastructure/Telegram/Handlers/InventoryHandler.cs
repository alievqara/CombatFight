using CombatFight.Application.Services;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class InventoryHandler
{
    private readonly IPlayerService _players;

    public InventoryHandler(IPlayerService players)
    {
        _players = players;
    }

    public async Task HandleAsync(
        ITelegramBotClient botClient, Message message, CancellationToken cancellationToken)
    {
        if (message.From is null)
            return;

        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null)
        {
            await botClient.SendMessage(message.Chat.Id, "Send /start to create your fighter first.",
                cancellationToken: cancellationToken);
            return;
        }

        var lines = player.InventoryItems
            .OrderBy(x => x.Item.Category)
            .Select(x => $"{x.Item.Icon} {x.Item.Name} x{x.Quantity} · {x.Item.Rarity}" +
                         (x.IsEquipped ? " ✅ Equipped" : string.Empty));
        var content = player.InventoryItems.Count == 0
            ? "Your inventory is empty."
            : string.Join(Environment.NewLine, lines);
        var text = $"🎒 INVENTORY{Environment.NewLine}{Environment.NewLine}{content}";

        await botClient.SendMessage(message.Chat.Id, text,
            cancellationToken: cancellationToken);
    }
}
