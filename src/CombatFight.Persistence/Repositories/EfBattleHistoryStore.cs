using CombatFight.Application.Features.Fight;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using Microsoft.EntityFrameworkCore;
namespace CombatFight.Persistence.Repositories;
public sealed class EfBattleHistoryStore : IBattleHistoryStore
{
    private readonly IDbContextFactory<CombatFightDbContext> _factory;
    public EfBattleHistoryStore(IDbContextFactory<CombatFightDbContext> factory)=>_factory=factory;
    public async Task SaveAsync(BattleRecord battle,CancellationToken ct=default)
    {
        await using var db=await _factory.CreateDbContextAsync(ct);
        await using var tx=await db.Database.BeginTransactionAsync(ct);
        var existing=await db.Battles.Include(x=>x.Rounds).SingleOrDefaultAsync(x=>x.Id==battle.Id,ct);
        var completing=existing is not null&&existing.Status==BattleStatus.Active&&battle.Status==BattleStatus.Completed;
        if(existing is null) db.Battles.Add(battle);
        else
        {
            existing.Status=battle.Status;existing.WinnerPlayerId=battle.WinnerPlayerId;existing.FinishedAtUtc=battle.FinishedAtUtc;
            var ids=existing.Rounds.Select(x=>x.Id).ToHashSet();
            foreach(var round in battle.Rounds.Where(x=>!ids.Contains(x.Id)))
                existing.Rounds.Add(new BattleRoundRecord{Id=round.Id,BattleId=existing.Id,RoundNumber=round.RoundNumber,PlayerOneAttackZone=round.PlayerOneAttackZone,PlayerOneDefenseZone=round.PlayerOneDefenseZone,PlayerTwoAttackZone=round.PlayerTwoAttackZone,PlayerTwoDefenseZone=round.PlayerTwoDefenseZone,PlayerOneDamage=round.PlayerOneDamage,PlayerTwoDamage=round.PlayerTwoDamage,PlayerOneHealthAfter=round.PlayerOneHealthAfter,PlayerTwoHealthAfter=round.PlayerTwoHealthAfter,CreatedAtUtc=round.CreatedAtUtc});
        }
        if(completing&&battle.WinnerPlayerId is Guid winnerId)
        {
            var winner=await db.Players.SingleAsync(x=>x.Id==winnerId,ct);
            var loserId=battle.PlayerOneId==winnerId?battle.PlayerTwoId:battle.PlayerOneId;
            var loser=await db.Players.SingleAsync(x=>x.Id==loserId,ct);
            var gold=winner.IsVip?375:250;var xp=winner.IsVip?300:200;
            winner.RefreshDailyCounters();winner.Gold+=gold;winner.AddExperience(xp);winner.ArenaWins++;winner.DailyWins++;winner.ArenaRank=Rank(winner.ArenaWins);
            loser.AddExperience(50);loser.ArenaLosses++;loser.ArenaRank=Rank(loser.ArenaWins);
            db.EconomyTransactions.Add(new EconomyTransaction{PlayerId=winnerId,Type=EconomyTransactionType.BattleReward,GoldDelta=gold,Description="Arena battle reward",CreatedAtUtc=DateTime.UtcNow});
        }
        await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
    }
    private static string Rank(int wins) => wins switch { >= 100 => "Diamond", >= 50 => "Platinum", >= 25 => "Gold", >= 10 => "Silver", _ => "Bronze" };
    public async Task<int> CountActiveAsync(CancellationToken ct=default){await using var db=await _factory.CreateDbContextAsync(ct);return await db.Battles.CountAsync(x=>x.Status==BattleStatus.Active,ct);}
}