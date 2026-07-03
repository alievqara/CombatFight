using CombatFight.Domain.Enums;
namespace CombatFight.Application.Features.Economy;
public interface IEconomyStore
{
    Task<bool> TransferGoldAsync(Guid senderId, Guid receiverId, int amount, CancellationToken ct = default);
    Task ApplyAsync(Guid playerId, EconomyTransactionType type, int goldDelta, int gemsDelta, string description, Guid? relatedPlayerId = null, Guid? relatedItemId = null, CancellationToken ct = default);
}