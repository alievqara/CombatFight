using CombatFight.Application.Services;
using CombatFight.Domain.Entities;

namespace CombatFight.Application.Features.Economy;

public sealed record GiftResult(bool Success, string Message, Player? Recipient = null);

public sealed class GiftService
{
    private readonly IPlayerService _players;
    private readonly object _sync = new();
    public GiftService(IPlayerService players) => _players = players;

    public async Task<GiftResult> SendGoldAsync(Player sender, string nickname, int amount)
    {
        if (amount is < 1 or > 10000) return new(false, "Gift amount must be between 1 and 10,000 Gold.");
        var recipient = (await _players.GetAllAsync()).FirstOrDefault(x => string.Equals(x.Username, nickname, StringComparison.OrdinalIgnoreCase));
        if (recipient is null) return new(false, "Player not found.");
        if (recipient.TelegramId == sender.TelegramId) return new(false, "You cannot send a gift to yourself.");
        lock (_sync)
        {
            if (sender.Gold < amount) return new(false, "Not enough Gold.");
            sender.Gold -= amount; recipient.Gold += amount;
        }
        return new(true, $"🎁 Sent {amount} Gold to {recipient.Username}. Balance: {sender.Gold}", recipient);
    }
}
