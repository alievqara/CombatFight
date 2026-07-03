using CombatFight.Infrastructure.Telegram.Handlers;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace CombatFight.Infrastructure.Telegram.Services;

public sealed class TelegramBotHostedService : BackgroundService
{
    private readonly ITelegramBotClient _botClient;
    private readonly UpdateRouter _router;

    public TelegramBotHostedService(ITelegramBotClient botClient, UpdateRouter router)
    {
        _botClient = botClient;
        _router = router;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _botClient.StartReceiving(
            HandleUpdateAsync,
            HandleErrorAsync,
            new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>() },
            stoppingToken);

        var me = await _botClient.GetMe(stoppingToken);
        Console.WriteLine($"BOT STARTED: @{me.Username}");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private Task HandleUpdateAsync(
        ITelegramBotClient botClient, Update update, CancellationToken cancellationToken) =>
        _router.HandleAsync(botClient, update, cancellationToken);

    private Task HandleErrorAsync(
        ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        Console.WriteLine($"BOT ERROR: {exception}");
        return Task.CompletedTask;
    }
}
