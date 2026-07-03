using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Entities;
public sealed class BattleRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerOneId { get; set; }
    public Guid PlayerTwoId { get; set; }
    public BattleStatus Status { get; set; } = BattleStatus.Active;
    public Guid? WinnerPlayerId { get; set; }
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAtUtc { get; set; }
    public List<BattleRoundRecord> Rounds { get; set; } = [];
}