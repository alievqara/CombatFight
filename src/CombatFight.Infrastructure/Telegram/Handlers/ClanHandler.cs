using System.Collections.Concurrent;
using CombatFight.Application.Features.Clans;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class ClanHandler
{
    private readonly ClanService _clans;
    private readonly IPlayerService _players;
    private readonly ConcurrentDictionary<long, string> _pending = new();
    public ClanHandler(ClanService clans, IPlayerService players) { _clans = clans; _players = players; }
    public bool IsAwaitingInput(long id) => _pending.ContainsKey(id);

    public async Task OpenAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) { await bot.SendMessage(message.Chat.Id, "Send /start first.", cancellationToken: token); return; }
        var clan = await _clans.GetForAsync(player, token);
        var info = clan is null ? "You are not in a clan." : $"👥 {clan.Name} · Level {clan.Level} · Members {clan.Members.Count}/100 · Score {clan.Score}";
        await bot.SendMessage(message.Chat.Id, info, replyMarkup: FeatureKeyboards.Clan(), cancellationToken: token);
    }

    public async Task BeginAsync(ITelegramBotClient bot, Message message, string mode, CancellationToken token)
    {
        if (message.From is null) return;
        _pending[message.From.Id] = mode;
        await bot.SendMessage(message.Chat.Id, mode == "create" ? "Enter new clan name:" : "Enter clan name to join:", cancellationToken: token);
    }

    public async Task HandleInputAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null || !_pending.TryRemove(message.From.Id, out var mode)) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) return;
        if (message.Text == "/cancel" || message.Text == "↩ Main Menu")
        { await bot.SendMessage(message.Chat.Id, "Clan action cancelled.", replyMarkup: MainMenuKeyboard.Get(player.LanguageCode), cancellationToken: token); return; }
        var result = mode == "create" ? await _clans.CreateAsync(player, message.Text ?? "", token) : await _clans.JoinAsync(player, message.Text ?? "", token);
        await bot.SendMessage(message.Chat.Id, result.Message, replyMarkup: FeatureKeyboards.Clan(), cancellationToken: token);
    }

    public async Task LeaveAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) return;
        await bot.SendMessage(message.Chat.Id, (await _clans.LeaveAsync(player, token)).Message, replyMarkup: FeatureKeyboards.Clan(), cancellationToken: token);
    }
}
