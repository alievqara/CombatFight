using System.Collections.Concurrent;
using CombatFight.Application.Services;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Features.Players;

public sealed class AccountCreationService
{
    private readonly IPlayerService _players;
    private readonly ConcurrentDictionary<long, RegistrationSession> _sessions = new();

    public AccountCreationService(IPlayerService players)
    {
        _players = players;
    }

    public async Task<AccountCreationResult> BeginAsync(long telegramId)
    {
        var player = await _players.GetByTelegramIdAsync(telegramId);
        if (player is not null)
            return new(true, RegistrationStep.Completed, Player: player);

        _sessions[telegramId] = new(RegistrationStep.AwaitingNickname);
        return new(true, RegistrationStep.AwaitingNickname);
    }

    public RegistrationStep GetStep(long telegramId) =>
        _sessions.TryGetValue(telegramId, out var session)
            ? session.Step
            : RegistrationStep.None;

    public async Task<AccountCreationResult> SubmitNicknameAsync(long telegramId, string nickname)
    {
        if (!_sessions.TryGetValue(telegramId, out var session)
            || session.Step != RegistrationStep.AwaitingNickname)
        {
            return new(false, RegistrationStep.None, "Start registration with /start first.");
        }

        nickname = nickname.Trim();
        if (!IsValidNickname(nickname))
        {
            return new(false, RegistrationStep.AwaitingNickname,
                "Nickname must be 3-20 characters and contain only letters, numbers or underscore.");
        }

        if (await _players.UsernameExistsAsync(nickname))
        {
            return new(false, RegistrationStep.AwaitingNickname,
                "This nickname is already taken. Choose another one.");
        }

        _sessions[telegramId] = new(RegistrationStep.AwaitingAvatar, nickname);
        return new(true, RegistrationStep.AwaitingAvatar);
    }

    public async Task<AccountCreationResult> ChooseAvatarAsync(long telegramId, CharacterType avatar)
    {
        if (!_sessions.TryGetValue(telegramId, out var session)
            || session.Step != RegistrationStep.AwaitingAvatar
            || string.IsNullOrWhiteSpace(session.Nickname))
        {
            return new(false, RegistrationStep.None, "Start registration with /start first.");
        }

        try
        {
            var player = await _players.CreateAsync(telegramId, session.Nickname, avatar);
            _sessions.TryRemove(telegramId, out _);
            return new(true, RegistrationStep.Completed, Player: player);
        }
        catch (InvalidOperationException ex)
        {
            _sessions[telegramId] = new(RegistrationStep.AwaitingNickname);
            return new(false, RegistrationStep.AwaitingNickname, ex.Message);
        }
    }

    private static bool IsValidNickname(string nickname) =>
        nickname.Length is >= 3 and <= 20
        && nickname.All(x => char.IsLetterOrDigit(x) || x == '_');

    private sealed record RegistrationSession(RegistrationStep Step, string? Nickname = null);
}
