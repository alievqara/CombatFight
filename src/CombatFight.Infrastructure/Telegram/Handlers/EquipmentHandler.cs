using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class EquipmentHandler
{
    private readonly IPlayerService _players;
    public EquipmentHandler(IPlayerService players) => _players = players;

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) return;
        var gear = player.InventoryItems.Where(x => x.Item.Slot is not null).ToArray();
        var content = gear.Length == 0 ? "No equipment." : string.Join(Environment.NewLine,
            gear.Select(x => $"{x.Item.Icon} {x.Item.Name} · {x.Item.Slot} {(x.IsEquipped ? "✅" : "")}"));
        var rows = gear.Select(x => new[] { new KeyboardButton($"{(x.IsEquipped ? "❌ Unequip" : "✅ Equip")}: {x.Item.Name}") }).ToList();
        rows.Add([new KeyboardButton("↩ Main Menu")]);
        await bot.SendMessage(message.Chat.Id, $"🧥 EQUIPMENT{Environment.NewLine}{Environment.NewLine}{content}",
            replyMarkup: new ReplyKeyboardMarkup(rows) { ResizeKeyboard = true, IsPersistent = true }, cancellationToken: token);
    }

    public async Task<bool> TryHandleSelectionAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null || message.Text is null) return false;
        var equip = message.Text.StartsWith("✅ Equip: ");
        var unequip = message.Text.StartsWith("❌ Unequip: ");
        if (!equip && !unequip) return false;
        var name = message.Text[(message.Text.IndexOf(':') + 1)..].Trim();
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        var inventory = player?.InventoryItems.FirstOrDefault(x => x.Item.Name == name && x.Item.Slot is not null);
        if (player is null || inventory is null) return true;
        if (equip)
        {
            foreach (var item in player.InventoryItems.Where(x => x.Item.Slot == inventory.Item.Slot)) item.IsEquipped = false;
            inventory.IsEquipped = true;
        }
        else inventory.IsEquipped = false;
        await bot.SendMessage(message.Chat.Id, equip ? $"✅ Equipped {name}." : $"❌ Unequipped {name}.",
            replyMarkup: MainMenuKeyboard.Get(player.LanguageCode), cancellationToken: token);
        return true;
    }
}
