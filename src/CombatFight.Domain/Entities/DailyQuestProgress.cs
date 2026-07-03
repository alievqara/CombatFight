namespace CombatFight.Domain.Entities;
public sealed class DailyQuestProgress
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerId { get; set; }
    public string QuestCode { get; set; } = string.Empty;
    public int Progress { get; set; }
    public bool IsCompleted { get; set; }
    public bool RewardClaimed { get; set; }
    public DateTime DateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}