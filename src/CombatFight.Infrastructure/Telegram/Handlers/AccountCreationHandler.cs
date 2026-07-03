using CombatFight.Application.Features.Players;
using CombatFight.Domain.Enums;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class AccountCreationHandler
{
    private readonly AccountCreationService _accounts;

    public AccountCreationHandler(AccountCreationService accounts)
    {
        _accounts = accounts;
    }

    public RegistrationStep GetStep(long telegramId) => _accounts.GetStep(telegramId);

    public async Task HandleStartAsync(
        ITelegramBotClient botClient, Message message, CancellationToken cancellationToken)
    {
        if (message.From is null)
            return;

        var result = await _accounts.BeginAsync(message.From.Id);
        if (result.Step == RegistrationStep.Completed && result.Player is not null)
        {
            await botClient.SendMessage(
                message.Chat.Id,
                $"Welcome back, {result.Player.Username}! ⚔",
                replyMarkup: MainMenuKeyboard.Get(result.Player.LanguageCode),
                cancellationToken: cancellationToken);
            return;
        }

        const string welcome = """
            🔥 Welcome to CombatFight 🔥

            Choose nickname:
            """;

        await botClient.SendMessage(
            message.Chat.Id,
            welcome,
            cancellationToken: cancellationToken);
    }

    public async Task HandleRegistrationInputAsync(
        ITelegramBotClient botClient, Message message, CancellationToken cancellationToken)
    {
        if (message.From is null)
            return;

        var text = message.Text?.Trim() ?? string.Empty;
        var step = _accounts.GetStep(message.From.Id);

        if (step == RegistrationStep.AwaitingNickname)
        {
            var result = await _accounts.SubmitNicknameAsync(message.From.Id, text);
            if (!result.Success)
            {
                await botClient.SendMessage(message.Chat.Id, result.Error!,
                    cancellationToken: cancellationToken);
                return;
            }

            await botClient.SendMessage(
                message.Chat.Id,
                "Choose Avatar:",
                replyMarkup: AvatarKeyboard.Get(),
                cancellationToken: cancellationToken);
            return;
        }

        if (step == RegistrationStep.AwaitingAvatar)
        {
            if (!TryParseAvatar(text, out var avatar))
            {
                await botClient.SendMessage(
                    message.Chat.Id,
                    "Please choose an avatar using the buttons below.",
                    replyMarkup: AvatarKeyboard.Get(),
                    cancellationToken: cancellationToken);
                return;
            }

            var result = await _accounts.ChooseAvatarAsync(message.From.Id, avatar);
            if (!result.Success || result.Player?.CurrentCharacter is null)
            {
                await botClient.SendMessage(
                    message.Chat.Id,
                    result.Error ?? "Account could not be created.",
                    cancellationToken: cancellationToken);
                return;
            }

            var player = result.Player;
            var created = $"""
                ✅ Fighter created!

                {player.CurrentCharacter.Icon} {player.Username}
                Level {player.Level} · Power {player.Power}
                🪙 {player.Gold} Gold · 💎 {player.Gems} Gems

                Your adventure begins now.
                """;

            await botClient.SendMessage(
                message.Chat.Id,
                created,
                replyMarkup: MainMenuKeyboard.Get(player.LanguageCode),
                cancellationToken: cancellationToken);
        }
    }

    private static bool TryParseAvatar(string text, out CharacterType avatar)
    {
        avatar = text switch
        {
            "🐺 Wolf" => CharacterType.Wolf,
            "🦁 Lion" => CharacterType.Lion,
            "🐻 Bear" => CharacterType.Bear,
            "🦅 Eagle" => CharacterType.Eagle,
            "🐉 Dragon" => CharacterType.Dragon,
            _ => default
        };

        return text is "🐺 Wolf" or "🦁 Lion" or "🐻 Bear" or "🦅 Eagle" or "🐉 Dragon";
    }
}
