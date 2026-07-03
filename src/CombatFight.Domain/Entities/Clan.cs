namespace CombatFight.Domain.Entities;
public sealed class Clan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public Guid OwnerPlayerId { get; set; }
    public long OwnerTelegramId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int Score { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public HashSet<long> MemberIds { get; set; } = [];
    public List<ClanMember> Members { get; set; } = [];
}