using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Clans;
public sealed class ClanService
{
    private readonly IClanStore _store;
    public ClanService(IClanStore store)=>_store=store;
    public async Task<ClanResult> CreateAsync(Player player,string name,CancellationToken ct=default)
    {name=name.Trim();if(name.Length is<3 or>20||!name.All(x=>char.IsLetterOrDigit(x)||x is ' ' or '_'))return new(false,"Clan name must be 3-20 letters, numbers, spaces or underscore.");var normalized=name.ToUpperInvariant();if(await _store.NameExistsAsync(normalized,ct))return new(false,"This clan name is already taken.");return await _store.CreateAsync(player,name,normalized,ct);}
    public Task<ClanResult> JoinAsync(Player player,string name,CancellationToken ct=default)=>_store.JoinAsync(player,name.Trim().ToUpperInvariant(),ct);
    public Task<ClanResult> LeaveAsync(Player player,CancellationToken ct=default)=>_store.LeaveAsync(player,ct);
    public Task<Clan?> GetForAsync(Player player,CancellationToken ct=default)=>_store.GetForAsync(player,ct);
    public Task<IReadOnlyCollection<Clan>> GetRankingsAsync(CancellationToken ct=default)=>_store.GetRankingsAsync(ct);
    public Task<int> CountAsync(CancellationToken ct=default)=>_store.CountAsync(ct);
}