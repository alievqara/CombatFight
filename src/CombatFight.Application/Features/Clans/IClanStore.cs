using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Clans;
public interface IClanStore
{
    Task<bool> NameExistsAsync(string normalizedName,CancellationToken ct=default);
    Task<ClanResult> CreateAsync(Player player,string name,string normalizedName,CancellationToken ct=default);
    Task<ClanResult> JoinAsync(Player player,string normalizedName,CancellationToken ct=default);
    Task<ClanResult> LeaveAsync(Player player,CancellationToken ct=default);
    Task<Clan?> GetForAsync(Player player,CancellationToken ct=default);
    Task<IReadOnlyCollection<Clan>> GetRankingsAsync(CancellationToken ct=default);
    Task<int> CountAsync(CancellationToken ct=default);
}