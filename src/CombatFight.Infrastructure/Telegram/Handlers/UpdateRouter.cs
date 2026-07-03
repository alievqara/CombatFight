using CombatFight.Application.Features.Arena;
using CombatFight.Application.Features.Players;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class UpdateRouter
{
    private readonly AccountCreationHandler _accounts; private readonly PresenceService _presence; private readonly IPlayerService _players;
    private readonly ILocalizationService _text; private readonly BattleHandler _battle; private readonly ProfileHandler _profile;
    private readonly InventoryHandler _inventory; private readonly EquipmentHandler _equipment; private readonly ArenaHandler _arena;
    private readonly GlobalChatHandler _chat; private readonly ClanHandler _clan; private readonly FriendsHandler _friends;
    private readonly GameMenuHandler _features; private readonly GiftHandler _gift; private readonly AdminHandler _admin;

    public UpdateRouter(AccountCreationHandler accounts,PresenceService presence,IPlayerService players,ILocalizationService text,
        BattleHandler battle,ProfileHandler profile,InventoryHandler inventory,EquipmentHandler equipment,ArenaHandler arena,
        GlobalChatHandler chat,ClanHandler clan,FriendsHandler friends,GameMenuHandler features,GiftHandler gift,AdminHandler admin)
    { _accounts=accounts;_presence=presence;_players=players;_text=text;_battle=battle;_profile=profile;_inventory=inventory;
      _equipment=equipment;_arena=arena;_chat=chat;_clan=clan;_friends=friends;_features=features;_gift=gift;_admin=admin; }

    public async Task HandleAsync(ITelegramBotClient bot,Update update,CancellationToken ct)
    {
        var message=update.Message;if(message?.From is null)return;var id=message.From.Id;var input=message.Text?.Trim()??string.Empty;
        _presence.MarkOnline(id);await _players.TouchActiveAsync(id,ct);
        if(await _admin.TryHandleAsync(bot,message,ct))return;
        if(_battle.IsInBattle(id)){await _battle.HandleAsync(bot,message,ct);return;}
        if(input=="/start"){await _accounts.HandleStartAsync(bot,message,ct);return;}
        if(_accounts.GetStep(id) is RegistrationStep.AwaitingLanguage or RegistrationStep.AwaitingNickname or RegistrationStep.AwaitingAvatar)
        {await _accounts.HandleRegistrationInputAsync(bot,message,ct);return;}
        if(_arena.IsAwaitingSearch(id)){await _arena.HandleSearchAsync(bot,message,ct);return;}
        if(await _arena.TryHandleActionAsync(bot,message,ct))return;
        if(_friends.IsAwaitingInput(id)){await _friends.HandleInputAsync(bot,message,ct);return;}
        if(await _friends.TryHandleActionAsync(bot,message,ct))return;
        if(_gift.IsAwaitingInput(id)){await _gift.HandleInputAsync(bot,message,ct);return;}
        if(_clan.IsAwaitingInput(id)){await _clan.HandleInputAsync(bot,message,ct);return;}
        if(_chat.IsActive(id)){await _chat.HandleAsync(bot,message,ct);return;}
        if(await _equipment.TryHandleSelectionAsync(bot,message,ct))return;
        if(await _features.HandleActionAsync(bot,message,ct))return;

        switch(input)
        {
            case "/profile":await _profile.HandleAsync(bot,message,ct);return;
            case "/settings":await _features.HandleMenuAsync(MenuCommand.Settings,bot,message,ct);return;
            case "/friends":await _friends.OpenAsync(bot,message,ct);return;
            case "/help":await _features.HandleMenuAsync(MenuCommand.Help,bot,message,ct);return;
            case "💸 Send Gold Gift":await _gift.BeginAsync(bot,message,ct);return;
            case "➕ Create Clan":await _clan.BeginAsync(bot,message,"create",ct);return;
            case "🔎 Join Clan":await _clan.BeginAsync(bot,message,"join",ct);return;
            case "ℹ Clan Info":await _clan.OpenAsync(bot,message,ct);return;
            case "🚪 Leave Clan":await _clan.LeaveAsync(bot,message,ct);return;
        }

        var command=MenuText.Resolve(input);
        switch(command)
        {
            case MenuCommand.Arena:await _arena.OpenAsync(bot,message,ct);break;
            case MenuCommand.Profile:await _profile.HandleAsync(bot,message,ct);break;
            case MenuCommand.Inventory:await _inventory.HandleAsync(bot,message,ct);break;
            case MenuCommand.Equipment:await _equipment.HandleAsync(bot,message,ct);break;
            case MenuCommand.Clan:await _clan.OpenAsync(bot,message,ct);break;
            case MenuCommand.GlobalChat:await _chat.EnterAsync(bot,message,ct);break;
            case MenuCommand.Friends:await _friends.OpenAsync(bot,message,ct);break;
            case MenuCommand.Unknown:
                var player=await _players.GetByTelegramIdAsync(id,ct);await bot.SendMessage(message.Chat.Id,_text.Get(player?.LanguageCode,"error.unknown"),cancellationToken:ct);break;
            default:await _features.HandleMenuAsync(command,bot,message,ct);break;
        }
    }
}