using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class FeatureKeyboards
{
    public static ReplyKeyboardMarkup Shop() => Make(new[] { "🗡 Buy Iron Sword - 300", "🛡 Buy Iron Armor - 350" }, new[] { "🧪 Buy Potion - 50" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Clan() => Make(new[] { "➕ Create Clan", "🔎 Join Clan" }, new[] { "ℹ Clan Info", "🚪 Leave Clan" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Quest() => Make(new[] { "✅ Claim Quest" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Pet() => Make(new[] { "🐺 Buy Wolf Cub - 500" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Mount() => Make(new[] { "🐎 Buy Horse - 800" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Premium() => Make(new[] { "💎 Activate VIP - 25 Gems" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Rewards() => Make(new[] { "🎁 Claim Daily Reward", "💸 Send Gold Gift" }, new[] { "↩ Main Menu" });
    public static ReplyKeyboardMarkup Settings() => Make(new[] { "🌍 Change Language" }, new[] { "⚔ Toggle Duel Invites" }, new[] { "🔔 Toggle Chat Notifications" }, new[] { "↩ Main Menu" });
    private static ReplyKeyboardMarkup Make(params string[][] rows) =>
        new(rows.Select(row => row.Select(x => new KeyboardButton(x)).ToArray()).ToArray()) { ResizeKeyboard = true, IsPersistent = true };
}
