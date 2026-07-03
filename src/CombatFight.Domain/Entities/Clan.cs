namespace CombatFight.Domain.Entities;

public sealed class Clan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public long OwnerTelegramId { get; set; }
    public HashSet<long> MemberIds { get; set; } = [];
    public int Level { get; set; } = 1;
    public int Score { get; set; }
}
