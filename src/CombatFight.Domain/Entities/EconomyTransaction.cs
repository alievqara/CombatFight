using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Entities;
public sealed class EconomyTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerId { get; set; }
    public EconomyTransactionType Type { get; set; }
    public int GoldDelta { get; set; }
    public int GemsDelta { get; set; }
    public Guid? RelatedPlayerId { get; set; }
    public Guid? RelatedItemId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}