using CombatFight.Application.Features.Players;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class UpdateRouter
{
    private readonly AccountCreationHandler _accounts;
    private readonly CombatFight.Application.Features.Arena.PresenceService _presence;
    private readonly BattleHandler _battle;
    private readonly ProfileHandler _profile;
    private readonly InventoryHandler _inventory;
    private readonly EquipmentHandler _equipment;
    private readonly ArenaHandler _arena;
    private readonly GlobalChatHandler _chat;
    private readonly ClanHandler _clan;
    private readonly GameMenuHandler _features;
    private readonly GiftHandler _gift;

    public UpdateRouter(AccountCreationHandler accounts, CombatFight.Application.Features.Arena.PresenceService presence, BattleHandler battle, ProfileHandler profile,
        InventoryHandler inventory, EquipmentHandler equipment, ArenaHandler arena,
        GlobalChatHandler chat, ClanHandler clan, GameMenuHandler features, GiftHandler gift)
    { _accounts = accounts; _presence = presence; _battle = battle; _profile = profile; _inventory = inventory;
      _equipment = equipment; _arena = arena; _chat = chat; _clan = clan; _features = features; _gift = gift; }

    public async Task HandleAsync(ITelegramBotClient bot, Update update, CancellationToken token)
    {
        var message = update.Message;
        if (message?.From is null) return;
        var id = message.From.Id;
        var text = message.Text?.Trim() ?? string.Empty;
        _presence.MarkOnline(id);

        if (_battle.IsInBattle(id)) { await _battle.HandleAsync(bot, message, token); return; }
        if (text == "/start") { await _accounts.HandleStartAsync(bot, message, token); return; }
        if (_accounts.GetStep(id) is RegistrationStep.AwaitingNickname or RegistrationStep.AwaitingAvatar)
        { await _accounts.HandleRegistrationInputAsync(bot, message, token); return; }
        if (_arena.IsAwaitingSearch(id)) { await _arena.HandleSearchAsync(bot, message, token); return; }
        if (await _arena.TryHandleActionAsync(bot, message, token)) return;
        if (_gift.IsAwaitingInput(id)) { await _gift.HandleInputAsync(bot, message, token); return; }
        if (_clan.IsAwaitingInput(id)) { await _clan.HandleInputAsync(bot, message, token); return; }
        if (_chat.IsActive(id)) { await _chat.HandleAsync(bot, message, token); return; }
        if (await _equipment.TryHandleSelectionAsync(bot, message, token)) return;
        if (await _features.HandleActionAsync(bot, message, token)) return;

        switch (text)
        {
            case "💸 Send Gold Gift": await _gift.BeginAsync(bot, message, token); return;
            case "➕ Create Clan": await _clan.BeginAsync(bot, message, "create", token); return;
            case "🔎 Join Clan": await _clan.BeginAsync(bot, message, "join", token); return;
            case "ℹ Clan Info": await _clan.OpenAsync(bot, message, token); return;
            case "🚪 Leave Clan": await _clan.LeaveAsync(bot, message, token); return;
        }

        var command = MenuText.Resolve(text);
        switch (command)
        {
            case MenuCommand.Arena: await _arena.OpenAsync(bot, message, token); break;
            case MenuCommand.Profile: await _profile.HandleAsync(bot, message, token); break;
            case MenuCommand.Inventory: await _inventory.HandleAsync(bot, message, token); break;
            case MenuCommand.Equipment: await _equipment.HandleAsync(bot, message, token); break;
            case MenuCommand.Clan: await _clan.OpenAsync(bot, message, token); break;
            case MenuCommand.GlobalChat: await _chat.EnterAsync(bot, message, token); break;
            case MenuCommand.Unknown:
                await bot.SendMessage(message.Chat.Id, "Unknown command. Use the menu or /start.", cancellationToken: token); break;
            default: await _features.HandleMenuAsync(command, bot, message, token); break;
        }
    }
}
