namespace CombatFight.Domain.Entities;
public sealed class Friendship
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerOneId { get; set; }
    public Guid PlayerTwoId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}