using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Entities;
public sealed class ClanMember
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClanId { get; set; }
    public Guid PlayerId { get; set; }
    public ClanRole Role { get; set; } = ClanRole.Member;
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}