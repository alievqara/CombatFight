using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Entities;
public sealed class FriendRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SenderPlayerId { get; set; }
    public Guid ReceiverPlayerId { get; set; }
    public FriendRequestStatus Status { get; set; } = FriendRequestStatus.Pending;
    public string? Message { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; set; }
}