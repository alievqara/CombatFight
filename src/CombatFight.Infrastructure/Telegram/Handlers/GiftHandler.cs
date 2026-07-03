using System.Collections.Concurrent;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class GiftHandler
{
    private readonly GiftService _gifts;
    private readonly IPlayerService _players;
    private readonly ConcurrentDictionary<long, byte> _pending = new();
    public GiftHandler(GiftService gifts, IPlayerService players) { _gifts = gifts; _players = players; }
    public bool IsAwaitingInput(long id) => _pending.ContainsKey(id);

    public async Task BeginAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        _pending[message.From.Id] = 0;
        await bot.SendMessage(message.Chat.Id, "🎁 Enter recipient nickname and Gold amount." + Environment.NewLine + "Example: QaraWolf 250" + Environment.NewLine + "Send /cancel to stop.", cancellationToken: token);
    }

    public async Task HandleInputAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var sender = await _players.GetByTelegramIdAsync(message.From.Id);
        if (sender is null) return;
        if (message.Text == "/cancel")
        { _pending.TryRemove(message.From.Id, out _); await bot.SendMessage(message.Chat.Id, "Gift cancelled.", replyMarkup: MainMenuKeyboard.Get(sender.LanguageCode), cancellationToken: token); return; }
        var parts = (message.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[1], out var amount))
        { await bot.SendMessage(message.Chat.Id, "Use format: Nickname 250", cancellationToken: token); return; }
        var result = await _gifts.SendGoldAsync(sender, parts[0], amount);
        if (result.Success) _pending.TryRemove(message.From.Id, out _);
        await bot.SendMessage(message.Chat.Id, result.Message, replyMarkup: result.Success ? MainMenuKeyboard.Get(sender.LanguageCode) : null, cancellationToken: token);
        if (result.Success && result.Recipient is not null)
        { try { await bot.SendMessage(result.Recipient.TelegramId, $"🎁 {sender.Username} sent you {amount} Gold!", cancellationToken: token); } catch { } }
    }
}
