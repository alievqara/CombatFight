namespace CombatFight.Domain.Entities;
public sealed class BattleRoundRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BattleId { get; set; }
    public int RoundNumber { get; set; }
    public string PlayerOneAttackZone { get; set; } = string.Empty;
    public string PlayerOneDefenseZone { get; set; } = string.Empty;
    public string PlayerTwoAttackZone { get; set; } = string.Empty;
    public string PlayerTwoDefenseZone { get; set; } = string.Empty;
    public int PlayerOneDamage { get; set; }
    public int PlayerTwoDamage { get; set; }
    public int PlayerOneHealthAfter { get; set; }
    public int PlayerTwoHealthAfter { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}