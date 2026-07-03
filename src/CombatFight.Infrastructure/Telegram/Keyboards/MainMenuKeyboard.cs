using Telegram.Bot.Types.ReplyMarkups;

namespace CombatFight.Infrastructure.Telegram.Keyboards;

public static class MainMenuKeyboard
{
    public static ReplyKeyboardMarkup Get(string language = "en")
    {
        var az = language == "az"; var tr = language == "tr";
        string Pick(string en, string azText, string trText) => az ? azText : tr ? trText : en;
        return new ReplyKeyboardMarkup(new[]
        {
            new KeyboardButton[] { "⚔ Arena", Pick("👤 Profile", "👤 Profil", "👤 Profil") },
            new KeyboardButton[] { Pick("🎒 Inventory", "🎒 İnventar", "🎒 Envanter"), Pick("🧥 Equipment", "🧥 Avadanlıq", "🧥 Ekipman") },
            new KeyboardButton[] { Pick("🛒 Shop", "🛒 Mağaza", "🛒 Mağaza"), "💎 Premium" },
            new KeyboardButton[] { Pick("🏆 Rankings", "🏆 Reytinq", "🏆 Sıralama"), Pick("📜 Quests", "📜 Tapşırıqlar", "📜 Görevler") },
            new KeyboardButton[] { Pick("👥 Clan", "👥 Klan", "👥 Klan"), Pick("💬 Global Chat", "💬 Qlobal Çat", "💬 Global Sohbet") },
            new KeyboardButton[] { Pick("🐾 Pets", "🐾 Heyvanlar", "🐾 Evcil Hayvanlar"), Pick("🐉 Mounts", "🐉 Miniklər", "🐉 Binekler") },
            new KeyboardButton[] { Pick("🎁 Rewards", "🎁 Mükafatlar", "🎁 Ödüller"), Pick("🌍 Language", "🌍 Dil", "🌍 Dil") },
            new KeyboardButton[] { Pick("⚙ Settings", "⚙ Tənzimləmələr", "⚙ Ayarlar"), Pick("❓ Help", "❓ Kömək", "❓ Yardım") }
        }) { ResizeKeyboard = true, IsPersistent = true };
    }
}
