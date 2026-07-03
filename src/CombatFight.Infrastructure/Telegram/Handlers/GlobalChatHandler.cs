using CombatFight.Application.Features.Chat;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class GlobalChatHandler
{
    private readonly GlobalChatService _chat;
    private readonly IPlayerService _players;
    private readonly IChatMessageStore _messages;
    public GlobalChatHandler(GlobalChatService chat, IPlayerService players, IChatMessageStore messages) { _chat = chat; _players = players; _messages = messages; }
    public bool IsActive(long id) => _chat.IsActive(id);

    public async Task EnterAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) { await bot.SendMessage(message.Chat.Id, "Send /start first.", cancellationToken: token); return; }
        var joined = _chat.Join(player.TelegramId);
        await bot.SendMessage(message.Chat.Id, $"💬 GLOBAL CHAT ROOM{Environment.NewLine}Members online: {_chat.GetMemberIds().Count}{Environment.NewLine}Only room members receive these messages.", replyMarkup: ChatKeyboard.Get(), cancellationToken: token);
        if (joined) await BroadcastSystem(bot, $"🟢 {player.Username} joined Global Chat.", player.TelegramId, token);
    }

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var sender = await _players.GetByTelegramIdAsync(message.From.Id);
        if (sender is null) return;
        if (message.Text is "/exit" or "↩ Main Menu" or "🚪 Leave Global Chat")
        {
            _chat.Leave(sender.TelegramId);
            await bot.SendMessage(message.Chat.Id, "Global Chat closed.", replyMarkup: MainMenuKeyboard.Get(sender.LanguageCode), cancellationToken: token);
            await BroadcastSystem(bot, $"🔴 {sender.Username} left Global Chat.", sender.TelegramId, token);
            return;
        }
        if (!_chat.CanSend(sender.TelegramId)) { await bot.SendMessage(message.Chat.Id, "Slow down — one message every 2 seconds.", cancellationToken: token); return; }
        var text = message.Text?.Trim(); if (string.IsNullOrWhiteSpace(text)) return; if (text.Length > 1000) { await bot.SendMessage(message.Chat.Id, "Message is too long.", cancellationToken: token); return; }
        await _messages.SaveAsync(new CombatFight.Domain.Entities.GlobalChatMessage { SenderPlayerId=sender.Id, MessageText=text, CreatedAtUtc=DateTime.UtcNow }, token);
        foreach (var memberId in _chat.GetMemberIds())
        {
            try { await bot.SendMessage(memberId, $"💬 {sender.Username}: {text}", cancellationToken: token); } catch { }
        }
    }

    private async Task BroadcastSystem(ITelegramBotClient bot, string text, long except, CancellationToken token)
    {
        foreach (var id in _chat.GetMemberIds().Where(x => x != except))
        {
            var player = await _players.GetByTelegramIdAsync(id);
            if (player?.ChatNotifications != true) continue;
            try { await bot.SendMessage(id, text, cancellationToken: token); } catch { }
        }
    }
}
