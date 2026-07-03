using CombatFight.Domain.Entities;

namespace CombatFight.Application.Features.Economy;

public sealed class RewardService
{
    private readonly object _sync = new();
    public FeatureResult ClaimDaily(Player player)
    {
        lock (_sync)
        {
            if (player.LastDailyRewardUtc is not null && DateTime.UtcNow - player.LastDailyRewardUtc < TimeSpan.FromHours(24))
            {
                var remaining = TimeSpan.FromHours(24) - (DateTime.UtcNow - player.LastDailyRewardUtc.Value);
                return new(false, $"Daily reward available in {remaining.Hours}h {remaining.Minutes}m.");
            }
            player.LastDailyRewardUtc = DateTime.UtcNow;
            player.Gold += 250; player.Gems += 1;
            return new(true, "🎁 Daily reward: 250 Gold + 1 Gem!");
        }
    }

    public FeatureResult ClaimDailyQuest(Player player)
    {
        lock (_sync)
        {
            player.RefreshDailyCounters();
            if (player.DailyWins < 3) return new(false, $"Daily quest: Win 3 fights ({player.DailyWins}/3).");
            if (player.LastQuestClaimUtc?.Date == DateTime.UtcNow.Date) return new(false, "Today's quest reward was already claimed.");
            player.LastQuestClaimUtc = DateTime.UtcNow;
            player.Gold += 600; player.AddExperience(300);
            return new(true, "📜 Quest complete: 600 Gold + 300 XP!");
        }
    }
}
