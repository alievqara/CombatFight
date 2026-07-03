namespace CombatFight.Domain.Entities;
public sealed class GlobalChatMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SenderPlayerId { get; set; }
    public string MessageText { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public string? ModerationReason { get; set; }
}