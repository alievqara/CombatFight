using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Fight;
public interface IBattleHistoryStore
{
    Task SaveAsync(BattleRecord battle,CancellationToken ct=default);
    Task<int> CountActiveAsync(CancellationToken ct=default);
}