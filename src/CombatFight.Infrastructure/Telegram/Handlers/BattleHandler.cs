using CombatFight.Application.Features.Fight;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class BattleHandler
{
    private readonly BattleService _battles;
    private readonly IPlayerService _players;
    private readonly IBattleHistoryStore _history;
    public BattleHandler(BattleService battles, IPlayerService players, IBattleHistoryStore history) { _battles = battles; _players = players; _history = history; }
    public bool IsInBattle(long id) => _battles.IsInBattle(id);

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var id = message.From.Id;
        var result = message.Text switch
        {
            "🎯 Head" => _battles.ChooseAttack(id, AttackZone.Head),
            "🎯 Body" => _battles.ChooseAttack(id, AttackZone.Body),
            "🎯 Legs" => _battles.ChooseAttack(id, AttackZone.Legs),
            "🛡 Head" => _battles.ChooseDefense(id, DefenseZone.Head),
            "🛡 Body" => _battles.ChooseDefense(id, DefenseZone.Body),
            "🛡 Legs" => _battles.ChooseDefense(id, DefenseZone.Legs),
            "✅ Submit Round" => _battles.Submit(id),
            "🧪 Potion" => _battles.UsePotion(id),
            "🏃 Escape" => _battles.Escape(id),
            _ => new BattleResult(false, false, false, "Choose attack, defense and submit the round.", id, id)
        };

        if (result.Broadcast && result.Record is not null) await _history.SaveAsync(result.Record, token);
        if (!result.Broadcast)
        {
            await bot.SendMessage(message.Chat.Id, result.Message, replyMarkup: BattleKeyboard.Get(), cancellationToken: token);
            return;
        }
        if (result.Finished)
        {
            var one = await _players.GetByTelegramIdAsync(result.PlayerOneId, token);
            var two = await _players.GetByTelegramIdAsync(result.PlayerTwoId, token);
            if (two is not null) await _players.SaveAsync(two, token);
            await bot.SendMessage(result.PlayerOneId, result.Message, replyMarkup: MainMenuKeyboard.Get(one?.LanguageCode ?? "en"), cancellationToken: token);
            if (result.PlayerTwoId != result.PlayerOneId)
                await bot.SendMessage(result.PlayerTwoId, result.Message, replyMarkup: MainMenuKeyboard.Get(two?.LanguageCode ?? "en"), cancellationToken: token);
            return;
        }
        await bot.SendMessage(result.PlayerOneId, result.Message, replyMarkup: BattleKeyboard.Get(), cancellationToken: token);
        await bot.SendMessage(result.PlayerTwoId, result.Message, replyMarkup: BattleKeyboard.Get(), cancellationToken: token);
    }
}
