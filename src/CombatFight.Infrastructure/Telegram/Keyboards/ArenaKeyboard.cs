using CombatFight.Domain.Entities;
using Telegram.Bot.Types.ReplyMarkups;

namespace CombatFight.Infrastructure.Telegram.Keyboards;

public static class ArenaKeyboard
{
    public static ReplyKeyboardMarkup Lobby(IEnumerable<Player> players, int page, int totalPages)
    {
        var rows = players.Select(x => new[] { new KeyboardButton($"⚔ Duel: {x.Username}") }).ToList();
        rows.Add([new KeyboardButton("🔎 Find Player"), new KeyboardButton("🔄 Refresh Arena")]);
        if (totalPages > 1) rows.Add([new KeyboardButton("⬅ Previous"), new KeyboardButton($"📄 {page}/{totalPages}"), new KeyboardButton("➡ Next")]);
        rows.Add([new KeyboardButton("↩ Main Menu")]);
        return new ReplyKeyboardMarkup(rows) { ResizeKeyboard = true, IsPersistent = true };
    }

    public static ReplyKeyboardMarkup Invitation() => new(new[]
    {
        new KeyboardButton[] { "✅ Accept Duel", "❌ Decline Duel" }
    }) { ResizeKeyboard = true, IsPersistent = true };
}
