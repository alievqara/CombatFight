using CombatFight.Application.Features.Clans;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Features.Fight;
using CombatFight.Application.Services;
using CombatFight.Domain.Enums;
namespace CombatFight.Application.Features.Admin;
public sealed record AdminStats(int TotalPlayers,int ActiveToday,int ActiveBattles,int TotalClans);
public sealed class AdminService
{
    private readonly IPlayerService _players;private readonly IClanStore _clans;private readonly IBattleHistoryStore _battles;private readonly IEconomyStore _economy;
    public AdminService(IPlayerService players,IClanStore clans,IBattleHistoryStore battles,IEconomyStore economy){_players=players;_clans=clans;_battles=battles;_economy=economy;}
    public async Task<AdminStats> StatsAsync(CancellationToken ct=default)=>new(await _players.CountAsync(ct),await _players.CountActiveSinceAsync(DateTime.UtcNow.AddDays(-1),ct),await _battles.CountActiveAsync(ct),await _clans.CountAsync(ct));
    public async Task<bool> GrantAsync(string nickname,int gold,int gems,CancellationToken ct=default){if(gold is<0 or>1000000||gems is<0 or>100000)return false;var player=await _players.GetByNicknameAsync(nickname,ct);if(player is null)return false;await _economy.ApplyAsync(player.Id,EconomyTransactionType.AdminGrant,gold,gems,"Admin grant",ct:ct);return true;}
}