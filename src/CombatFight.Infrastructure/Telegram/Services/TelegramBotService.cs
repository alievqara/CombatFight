using CombatFight.Infrastructure.Telegram.Handlers;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace CombatFight.Infrastructure.Telegram.Services;

public sealed class TelegramBotService
{
    private readonly ITelegramBotClient _botClient;
    private readonly UpdateRouter _router;

    public TelegramBotService(ITelegramBotClient botClient, UpdateRouter router)
    {
        _botClient = botClient;
        _router = router;
    }

    public void Start(CancellationToken cancellationToken) =>
        _botClient.StartReceiving(
            (client, update, token) => _router.HandleAsync(client, update, token),
            (_, exception, _) =>
            {
                Console.WriteLine($"BOT ERROR: {exception}");
                return Task.CompletedTask;
            },
            new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() },
            cancellationToken);
}
