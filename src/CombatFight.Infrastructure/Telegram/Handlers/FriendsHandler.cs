using CombatFight.Domain.Entities;
using System.Collections.Concurrent;
using CombatFight.Application.Features.Friends;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class FriendsHandler
{
    private readonly FriendshipService _friends;
    private readonly IPlayerService _players;
    private readonly ILocalizationService _text;
    private readonly ArenaHandler _arena;
    private readonly ConcurrentDictionary<long,string> _pending = new();
    public FriendsHandler(FriendshipService friends, IPlayerService players, ILocalizationService text, ArenaHandler arena)
    { _friends=friends; _players=players; _text=text; _arena=arena; }
    public bool IsAwaitingInput(long id) => _pending.ContainsKey(id);

    public async Task OpenAsync(ITelegramBotClient bot, Message message, CancellationToken ct)
    {
        var player=await Current(message,ct); if(player is null)return;
        await bot.SendMessage(message.Chat.Id,_text.Get(player.LanguageCode,"friends.title"),replyMarkup:FriendsKeyboard.Get(player.LanguageCode,_text),cancellationToken:ct);
    }

    public async Task<bool> TryHandleActionAsync(ITelegramBotClient bot, Message message, CancellationToken ct)
    {
        if(message.From is null||message.Text is null)return false;
        var player=await Current(message,ct); if(player is null)return false;
        var input=message.Text;
        if(Matches(input,"friends.my")){await ShowFriends(bot,message,player,ct);return true;}
        if(Matches(input,"friends.incoming")){await ShowIncoming(bot,message,player,ct);return true;}
        if(Matches(input,"friends.sent")){await ShowSent(bot,message,player,ct);return true;}
        if(Matches(input,"friends.blocked")){await ShowBlocked(bot,message,player,ct);return true;}
        if(Matches(input,"friends.add")){return await Begin(bot,message,"add",player,ct);}
        if(Matches(input,"friends.remove")){return await Begin(bot,message,"remove",player,ct);}
        if(Matches(input,"friends.block")){return await Begin(bot,message,"block",player,ct);}
        if(Matches(input,"friends.unblock")){return await Begin(bot,message,"unblock",player,ct);}
        if(Matches(input,"friends.duel")){return await Begin(bot,message,"duel",player,ct);}
        if(input.StartsWith("✅ Friend Accept:")&&Guid.TryParse(input[(input.IndexOf(':') + 1)..].Trim(),out var acceptId))
        {var result=await _friends.AcceptAsync(player,acceptId,ct);await SendResult(bot,message,player,result,ct);return true;}
        if(input.StartsWith("❌ Friend Decline:")&&Guid.TryParse(input[(input.IndexOf(':') + 1)..].Trim(),out var declineId))
        {var result=await _friends.DeclineAsync(player,declineId,ct);await SendResult(bot,message,player,result,ct);return true;}
        return false;
    }

    public async Task HandleInputAsync(ITelegramBotClient bot,Message message,CancellationToken ct)
    {
        if(message.From is null||!_pending.TryRemove(message.From.Id,out var mode))return;
        var player=await Current(message,ct);if(player is null)return;
        if(message.Text is "/cancel" or "↩ Main Menu"){await OpenAsync(bot,message,ct);return;}
        var nickname=message.Text?.Trim()??string.Empty;
        FriendshipResult result;
        switch(mode)
        {
            case "add":result=await _friends.SendRequestAsync(player,nickname,ct:ct);break;
            case "remove":result=await _friends.RemoveAsync(player,nickname,ct);break;
            case "block":result=await _friends.BlockAsync(player,nickname,ct);break;
            case "unblock":result=await _friends.UnblockAsync(player,nickname,ct);break;
            case "duel":
                var target=await _players.GetByNicknameAsync(nickname,ct);
                if(target is null){result=new(false,"error.player_not_found");break;}
                if(!await _friends.AreFriendsAsync(player.Id,target.Id,ct)){result=new(false,"friends.not_friends",target);break;}
                await _arena.InviteFriendAsync(bot,message,target,ct);return;
            default:return;
        }
        await SendResult(bot,message,player,result,ct);
        if(result.Success&&result.OtherPlayer is not null&&mode=="add")
        {try{await bot.SendMessage(result.OtherPlayer.TelegramId,$"🤝 {player.Username} sent you a friend request.",cancellationToken:ct);}catch{}}
    }

    private async Task<bool> Begin(ITelegramBotClient bot,Message message,string mode,Player player,CancellationToken ct)
    {_pending[player.TelegramId]=mode;await bot.SendMessage(message.Chat.Id,_text.Get(player.LanguageCode,"friends.nickname_prompt"),cancellationToken:ct);return true;}
    private async Task ShowFriends(ITelegramBotClient bot,Message message,Player player,CancellationToken ct)
    {var list=await _friends.GetFriendsAsync(player,ct);var now=DateTime.UtcNow;var body=list.Count==0?_text.Get(player.LanguageCode,"friends.none"):string.Join(Environment.NewLine,list.Select(x=>$"• {x.Username} · {_text.Get(player.LanguageCode,now-x.LastActiveAtUtc<=TimeSpan.FromMinutes(10)?"presence.online":"presence.offline")}"));await bot.SendMessage(message.Chat.Id,body,cancellationToken:ct);}
    private async Task ShowIncoming(ITelegramBotClient bot,Message message,Player player,CancellationToken ct)
    {var requests=await _friends.GetIncomingAsync(player,ct);if(requests.Count==0){await bot.SendMessage(message.Chat.Id,_text.Get(player.LanguageCode,"friends.none"),cancellationToken:ct);return;}var rows=requests.Select(x=>new[]{new KeyboardButton($"✅ Friend Accept: {x.Id}"),new KeyboardButton($"❌ Friend Decline: {x.Id}")}).ToArray();await bot.SendMessage(message.Chat.Id,$"{requests.Count} pending request(s)",replyMarkup:new ReplyKeyboardMarkup(rows){ResizeKeyboard=true},cancellationToken:ct);}
    private async Task ShowSent(ITelegramBotClient bot,Message message,Player player,CancellationToken ct)
    {var requests=await _friends.GetSentAsync(player,ct);var all=await _players.GetAllAsync(ct);var names=requests.Select(r=>all.FirstOrDefault(x=>x.Id==r.ReceiverPlayerId)?.Username??r.ReceiverPlayerId.ToString());await bot.SendMessage(message.Chat.Id,requests.Count==0?_text.Get(player.LanguageCode,"friends.none"):string.Join(Environment.NewLine,names),cancellationToken:ct);}
    private async Task ShowBlocked(ITelegramBotClient bot,Message message,Player player,CancellationToken ct)
    {var list=await _friends.GetBlockedAsync(player,ct);await bot.SendMessage(message.Chat.Id,list.Count==0?_text.Get(player.LanguageCode,"friends.none"):string.Join(Environment.NewLine,list.Select(x=>$"• {x.Username}")),cancellationToken:ct);}
    private async Task SendResult(ITelegramBotClient bot,Message message,Player player,FriendshipResult result,CancellationToken ct)
    {var arg=result.OtherPlayer?.Username??string.Empty;await bot.SendMessage(message.Chat.Id,_text.Get(player.LanguageCode,result.Key,arg),replyMarkup:FriendsKeyboard.Get(player.LanguageCode,_text),cancellationToken:ct);}
    private bool Matches(string input,string key)=>_text.SupportedLanguages.Any(x=>input==_text.Get(x,key));
    private Task<Player?> Current(Message message,CancellationToken ct)=>message.From is null?Task.FromResult<Player?>(null):_players.GetByTelegramIdAsync(message.From.Id,ct);
}