using System.Data;
using CombatFight.Application.Features.Economy;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using Microsoft.EntityFrameworkCore;
namespace CombatFight.Persistence.Repositories;
public sealed class EfEconomyStore : IEconomyStore
{
    private readonly IDbContextFactory<CombatFightDbContext> _factory;
    public EfEconomyStore(IDbContextFactory<CombatFightDbContext> factory)=>_factory=factory;
    public async Task<bool> TransferGoldAsync(Guid senderId,Guid receiverId,int amount,CancellationToken ct=default)
    {
        if(amount<=0)return false;await using var db=await _factory.CreateDbContextAsync(ct);await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        var sender=await db.Players.SingleAsync(x=>x.Id==senderId,ct);var receiver=await db.Players.SingleAsync(x=>x.Id==receiverId,ct);
        if(sender.Gold<amount)return false;sender.Gold-=amount;receiver.Gold+=amount;var now=DateTime.UtcNow;
        db.EconomyTransactions.AddRange(
            new EconomyTransaction{PlayerId=senderId,Type=EconomyTransactionType.GiftSent,GoldDelta=-amount,RelatedPlayerId=receiverId,Description="Player gift",CreatedAtUtc=now},
            new EconomyTransaction{PlayerId=receiverId,Type=EconomyTransactionType.GiftReceived,GoldDelta=amount,RelatedPlayerId=senderId,Description="Player gift",CreatedAtUtc=now});
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return true;
    }
    public async Task ApplyAsync(Guid playerId,EconomyTransactionType type,int goldDelta,int gemsDelta,string description,Guid? relatedPlayerId=null,Guid? relatedItemId=null,CancellationToken ct=default)
    {
        await using var db=await _factory.CreateDbContextAsync(ct);await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        var player=await db.Players.SingleAsync(x=>x.Id==playerId,ct);if(player.Gold+goldDelta<0||player.Gems+gemsDelta<0)throw new InvalidOperationException("Insufficient balance.");
        player.Gold+=goldDelta;player.Gems+=gemsDelta;db.EconomyTransactions.Add(new EconomyTransaction{PlayerId=playerId,Type=type,GoldDelta=goldDelta,GemsDelta=gemsDelta,RelatedPlayerId=relatedPlayerId,RelatedItemId=relatedItemId,Description=description,CreatedAtUtc=DateTime.UtcNow});
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
    }
}