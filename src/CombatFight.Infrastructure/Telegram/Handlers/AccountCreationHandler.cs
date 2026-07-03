using CombatFight.Application.Features.Players;
using CombatFight.Application.Services;
using CombatFight.Domain.Enums;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;
namespace CombatFight.Infrastructure.Telegram.Handlers;
public sealed class AccountCreationHandler
{
    private readonly AccountCreationService _accounts;private readonly ILocalizationService _text;
    public AccountCreationHandler(AccountCreationService accounts,ILocalizationService text){_accounts=accounts;_text=text;}
    public RegistrationStep GetStep(long id)=>_accounts.GetStep(id);
    public async Task HandleStartAsync(ITelegramBotClient bot,Message message,CancellationToken ct)
    {if(message.From is null)return;var result=await _accounts.BeginAsync(message.From.Id,ct);if(result.Player is not null){await bot.SendMessage(message.Chat.Id,$"Welcome back, {result.Player.Username}! ⚔",replyMarkup:MainMenuKeyboard.Get(result.Player.LanguageCode),cancellationToken:ct);return;}await bot.SendMessage(message.Chat.Id,_text.Get("en","language.choose"),replyMarkup:LanguageKeyboard.Get(),cancellationToken:ct);}
    public async Task HandleRegistrationInputAsync(ITelegramBotClient bot,Message message,CancellationToken ct)
    {if(message.From is null)return;var id=message.From.Id;var input=message.Text?.Trim()??string.Empty;var step=_accounts.GetStep(id);
        if(step==RegistrationStep.AwaitingLanguage){if(!LanguageKeyboard.TryGetCode(input,out var code)){await bot.SendMessage(message.Chat.Id,_text.Get("en","language.choose"),replyMarkup:LanguageKeyboard.Get(),cancellationToken:ct);return;}var result=_accounts.SubmitLanguage(id,code);await bot.SendMessage(message.Chat.Id,_text.Get(code,"account.welcome")+Environment.NewLine+Environment.NewLine+_text.Get(code,"account.nickname_prompt"),cancellationToken:ct);return;}
        var language=_accounts.GetLanguage(id);
        if(step==RegistrationStep.AwaitingNickname){var result=await _accounts.SubmitNicknameAsync(id,input,ct);if(!result.Success){await bot.SendMessage(message.Chat.Id,_text.Get(language,result.Error??"error.generic"),cancellationToken:ct);return;}await bot.SendMessage(message.Chat.Id,_text.Get(language,"account.avatar_prompt"),replyMarkup:AvatarKeyboard.Get(),cancellationToken:ct);return;}
        if(step==RegistrationStep.AwaitingAvatar){if(!TryAvatar(input,out var avatar)){await bot.SendMessage(message.Chat.Id,_text.Get(language,"account.avatar_prompt"),replyMarkup:AvatarKeyboard.Get(),cancellationToken:ct);return;}var result=await _accounts.ChooseAvatarAsync(id,avatar,ct);if(!result.Success||result.Player?.CurrentCharacter is null){await bot.SendMessage(message.Chat.Id,_text.Get(language,result.Error??"error.generic"),cancellationToken:ct);return;}var p=result.Player;await bot.SendMessage(message.Chat.Id,$"✅ {p.CurrentCharacter.Icon} {p.Username}{Environment.NewLine}Level {p.Level} · Power {p.Power}{Environment.NewLine}🪙 {p.Gold} · 💎 {p.Gems}",replyMarkup:MainMenuKeyboard.Get(p.LanguageCode),cancellationToken:ct);}}
    private static bool TryAvatar(string text,out CharacterType avatar){avatar=text switch{"🐺 Wolf"=>CharacterType.Wolf,"🦁 Lion"=>CharacterType.Lion,"🐻 Bear"=>CharacterType.Bear,"🦅 Eagle"=>CharacterType.Eagle,"🐉 Dragon"=>CharacterType.Dragon,_=>default};return text is "🐺 Wolf" or "🦁 Lion" or "🐻 Bear" or "🦅 Eagle" or "🐉 Dragon";}
}