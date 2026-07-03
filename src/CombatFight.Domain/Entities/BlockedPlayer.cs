namespace CombatFight.Domain.Entities;
public sealed class BlockedPlayer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BlockerPlayerId { get; set; }
    public Guid BlockedPlayerId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}