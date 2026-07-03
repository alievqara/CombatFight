using System.Collections.Concurrent;
using CombatFight.Application.Services;
using CombatFight.Domain.Enums;
namespace CombatFight.Application.Features.Players;
public sealed class AccountCreationService
{
    private readonly IPlayerService _players;
    private readonly ILocalizationService _localization;
    private readonly ConcurrentDictionary<long,RegistrationSession> _sessions=new();
    public AccountCreationService(IPlayerService players,ILocalizationService localization){_players=players;_localization=localization;}
    public async Task<AccountCreationResult> BeginAsync(long telegramId,CancellationToken ct=default)
    {var player=await _players.GetByTelegramIdAsync(telegramId,ct);if(player is not null)return new(true,RegistrationStep.Completed,Player:player);_sessions[telegramId]=new(RegistrationStep.AwaitingLanguage,"en");return new(true,RegistrationStep.AwaitingLanguage);}
    public RegistrationStep GetStep(long id)=>_sessions.TryGetValue(id,out var s)?s.Step:RegistrationStep.None;
    public string GetLanguage(long id)=>_sessions.TryGetValue(id,out var s)?s.LanguageCode:"en";
    public AccountCreationResult SubmitLanguage(long id,string code)
    {if(!_sessions.TryGetValue(id,out var s)||s.Step!=RegistrationStep.AwaitingLanguage)return new(false,RegistrationStep.None,"registration.start_first");var language=_localization.NormalizeLanguage(code);_sessions[id]=s with{Step=RegistrationStep.AwaitingNickname,LanguageCode=language};return new(true,RegistrationStep.AwaitingNickname);}
    public async Task<AccountCreationResult> SubmitNicknameAsync(long id,string nickname,CancellationToken ct=default)
    {if(!_sessions.TryGetValue(id,out var s)||s.Step!=RegistrationStep.AwaitingNickname)return new(false,RegistrationStep.None,"registration.start_first");nickname=nickname.Trim();if(!IsValidNickname(nickname))return new(false,RegistrationStep.AwaitingNickname,"account.nickname_invalid");if(await _players.UsernameExistsAsync(nickname,ct))return new(false,RegistrationStep.AwaitingNickname,"account.nickname_taken");_sessions[id]=s with{Step=RegistrationStep.AwaitingAvatar,Nickname=nickname};return new(true,RegistrationStep.AwaitingAvatar);}
    public async Task<AccountCreationResult> ChooseAvatarAsync(long id,CharacterType avatar,CancellationToken ct=default)
    {if(!_sessions.TryGetValue(id,out var s)||s.Step!=RegistrationStep.AwaitingAvatar||string.IsNullOrWhiteSpace(s.Nickname))return new(false,RegistrationStep.None,"registration.start_first");try{var player=await _players.CreateAsync(id,s.Nickname,avatar,s.LanguageCode,ct);_sessions.TryRemove(id,out _);return new(true,RegistrationStep.Completed,Player:player);}catch{return new(false,RegistrationStep.AwaitingNickname,"account.nickname_taken");}}
    private static bool IsValidNickname(string value)=>value.Length is>=3 and<=20&&value.All(x=>char.IsLetterOrDigit(x)||x=='_');
    private sealed record RegistrationSession(RegistrationStep Step,string LanguageCode,string? Nickname=null);
}