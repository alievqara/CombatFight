using CombatFight.Application.Services;
using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Economy;
public sealed record GiftResult(bool Success,string Message,Player? Recipient=null);
public sealed class GiftService
{
    private readonly IPlayerService _players;private readonly IEconomyStore _economy;
    public GiftService(IPlayerService players,IEconomyStore economy){_players=players;_economy=economy;}
    public async Task<GiftResult> SendGoldAsync(Player sender,string nickname,int amount,CancellationToken ct=default)
    {
        if(amount is<1 or>10000)return new(false,"Gift amount must be between 1 and 10,000 Gold.");
        var receiver=await _players.GetByNicknameAsync(nickname,ct);if(receiver is null)return new(false,"Player not found.");
        if(receiver.Id==sender.Id)return new(false,"You cannot send a gift to yourself.");
        if(!await _economy.TransferGoldAsync(sender.Id,receiver.Id,amount,ct))return new(false,"Not enough Gold.");
        sender.Gold-=amount;receiver.Gold+=amount;
        return new(true,$"🎁 Sent {amount} Gold to {receiver.Username}. Balance: {sender.Gold}",receiver);
    }
}