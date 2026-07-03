using System.Collections.Concurrent;
using CombatFight.Application.Features.Arena;
using CombatFight.Application.Features.Fight;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class ArenaHandler
{
    private const int PageSize = 10;
    private readonly IPlayerService _players;
    private readonly PresenceService _presence;
    private readonly DuelInvitationService _invites;
    private readonly BattleService _battles;
    private readonly IBattleHistoryStore _history;
    private readonly ConcurrentDictionary<long, int> _pages = new();
    private readonly ConcurrentDictionary<long, byte> _searching = new();

    public ArenaHandler(IPlayerService players, PresenceService presence, DuelInvitationService invites, BattleService battles, IBattleHistoryStore history)
    { _players = players; _presence = presence; _invites = invites; _battles = battles; _history = history; }

    public bool IsAwaitingSearch(long id) => _searching.ContainsKey(id);

    public async Task OpenAsync(ITelegramBotClient bot, Message message, CancellationToken token, int? requestedPage = null)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) { await bot.SendMessage(message.Chat.Id, "Send /start first.", cancellationToken: token); return; }
        var onlineIds = _presence.GetOnlineIds().ToHashSet();
        var online = (await _players.GetAllAsync())
            .Where(x => x.TelegramId != player.TelegramId && onlineIds.Contains(x.TelegramId) && !_battles.IsInBattle(x.TelegramId))
            .OrderByDescending(x => x.Power).ThenBy(x => x.Username).ToArray();
        var pages = Math.Max(1, (int)Math.Ceiling(online.Length / (double)PageSize));
        var page = Math.Clamp(requestedPage ?? _pages.GetValueOrDefault(player.TelegramId, 1), 1, pages);
        _pages[player.TelegramId] = page;
        var visible = online.Skip((page - 1) * PageSize).Take(PageSize).ToArray();
        var list = visible.Length == 0 ? "No other online players yet." : string.Join(Environment.NewLine,
            visible.Select((x, i) => $"{(page - 1) * PageSize + i + 1}. {x.Username} · Lv.{x.Level} · {x.Power} Power · {x.ArenaRank}"));
        await bot.SendMessage(message.Chat.Id,
            $"⚔ ARENA LOBBY · Online: {online.Length + 1}{Environment.NewLine}{Environment.NewLine}{list}{Environment.NewLine}{Environment.NewLine}Choose a player or search by nickname.",
            replyMarkup: ArenaKeyboard.Lobby(visible, page, pages), cancellationToken: token);
    }

    public async Task<bool> TryHandleActionAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null || message.Text is null) return false;
        var text = message.Text;
        if (text == "🔎 Find Player")
        { _searching[message.From.Id] = 0; await bot.SendMessage(message.Chat.Id, "Enter exact nickname:", cancellationToken: token); return true; }
        if (text == "🔄 Refresh Arena") { await OpenAsync(bot, message, token); return true; }
        if (text == "⬅ Previous") { await OpenAsync(bot, message, token, _pages.GetValueOrDefault(message.From.Id, 1) - 1); return true; }
        if (text == "➡ Next") { await OpenAsync(bot, message, token, _pages.GetValueOrDefault(message.From.Id, 1) + 1); return true; }
        if (text.StartsWith("📄 ")) return true;
        if (text.StartsWith("⚔ Duel: ")) { await InviteByNickname(bot, message, text[8..].Trim(), token); return true; }
        if (text == "✅ Accept Duel") { await Accept(bot, message, token); return true; }
        if (text == "❌ Decline Duel") { await Decline(bot, message, token); return true; }
        return false;
    }

    public async Task HandleSearchAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        _searching.TryRemove(message.From.Id, out _);
        if (message.Text == "/cancel")
        {
            var player = await _players.GetByTelegramIdAsync(message.From.Id);
            await bot.SendMessage(message.Chat.Id, "Search cancelled.", replyMarkup: MainMenuKeyboard.Get(player?.LanguageCode ?? "en"), cancellationToken: token);
            return;
        }
        await InviteByNickname(bot, message, message.Text?.Trim() ?? string.Empty, token);
    }

    public Task InviteFriendAsync(ITelegramBotClient bot, Message message, CombatFight.Domain.Entities.Player target, CancellationToken token) => InviteByNickname(bot, message, target.Username, token);

    private async Task InviteByNickname(ITelegramBotClient bot, Message message, string nickname, CancellationToken token)
    {
        var challenger = await _players.GetByTelegramIdAsync(message.From!.Id);
        var target = (await _players.GetAllAsync()).FirstOrDefault(x => string.Equals(x.Username, nickname, StringComparison.OrdinalIgnoreCase));
        if (challenger is null || target is null) { await bot.SendMessage(message.Chat.Id, "Player not found.", cancellationToken: token); return; }
        if (!_presence.IsOnline(target.TelegramId)) { await bot.SendMessage(message.Chat.Id, "Player is offline.", cancellationToken: token); return; }
        if (_battles.IsInBattle(target.TelegramId)) { await bot.SendMessage(message.Chat.Id, "Player is currently fighting.", cancellationToken: token); return; }
        var result = _invites.Invite(challenger, target);
        await bot.SendMessage(message.Chat.Id, result.Message, cancellationToken: token);
        if (result.Success)
            await bot.SendMessage(target.TelegramId, $"⚔ {challenger.Username} challenged you to a duel! Invitation expires in 2 minutes.", replyMarkup: ArenaKeyboard.Invitation(), cancellationToken: token);
    }

    private async Task Accept(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        var invite = _invites.Accept(message.From!.Id);
        if (invite is null || DateTime.UtcNow - invite.CreatedUtc > TimeSpan.FromMinutes(2))
        { await bot.SendMessage(message.Chat.Id, "Invitation expired.", cancellationToken: token); return; }
        var challenger = await _players.GetByTelegramIdAsync(invite.ChallengerId);
        var target = await _players.GetByTelegramIdAsync(invite.TargetId);
        if (challenger is null || target is null || _battles.IsInBattle(challenger.TelegramId))
        { await bot.SendMessage(message.Chat.Id, "Duel is no longer available.", cancellationToken: token); return; }
        var result = _battles.Start(challenger, target);
        if (result.Record is not null) await _history.SaveAsync(result.Record, token);
        await bot.SendMessage(challenger.TelegramId, result.Message, replyMarkup: BattleKeyboard.Get(), cancellationToken: token);
        await bot.SendMessage(target.TelegramId, result.Message, replyMarkup: BattleKeyboard.Get(), cancellationToken: token);
    }

    private async Task Decline(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        var invite = _invites.Decline(message.From!.Id);
        if (invite is null) { await bot.SendMessage(message.Chat.Id, "No pending invitation.", cancellationToken: token); return; }
        var target = await _players.GetByTelegramIdAsync(invite.TargetId);
        await bot.SendMessage(message.Chat.Id, "Duel declined.", replyMarkup: MainMenuKeyboard.Get(target?.LanguageCode ?? "en"), cancellationToken: token);
        try { await bot.SendMessage(invite.ChallengerId, $"{target?.Username ?? "Player"} declined your duel invitation.", cancellationToken: token); } catch { }
    }
}
