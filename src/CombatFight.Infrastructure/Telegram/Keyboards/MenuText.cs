namespace CombatFight.Infrastructure.Telegram.Keyboards;

public static class MenuText
{
    public static MenuCommand Resolve(string text) => text switch
    {
        "⚔ Arena" => MenuCommand.Arena,
        "👤 Profile" or "👤 Profil" => MenuCommand.Profile,
        "🎒 Inventory" or "🎒 İnventar" or "🎒 Envanter" => MenuCommand.Inventory,
        "🧥 Equipment" or "🧥 Avadanlıq" or "🧥 Ekipman" => MenuCommand.Equipment,
        "🛒 Shop" or "🛒 Mağaza" => MenuCommand.Shop,
        "💎 Premium" => MenuCommand.Premium,
        "🏆 Rankings" or "🏆 Reytinq" or "🏆 Sıralama" => MenuCommand.Rankings,
        "📜 Quests" or "📜 Tapşırıqlar" or "📜 Görevler" => MenuCommand.Quests,
        "👥 Clan" or "👥 Klan" => MenuCommand.Clan,
        "💬 Global Chat" or "💬 Qlobal Çat" or "💬 Global Sohbet" => MenuCommand.GlobalChat,
        "🐾 Pets" or "🐾 Heyvanlar" or "🐾 Evcil Hayvanlar" => MenuCommand.Pets,
        "🐉 Mounts" or "🐉 Miniklər" or "🐉 Binekler" => MenuCommand.Mounts,
        "🎁 Rewards" or "🎁 Mükafatlar" or "🎁 Ödüller" => MenuCommand.Rewards,
        "🌍 Language" or "🌍 Dil" => MenuCommand.Language,
        "⚙ Settings" or "⚙ Tənzimləmələr" or "⚙ Ayarlar" => MenuCommand.Settings,
        "❓ Help" or "❓ Kömək" or "❓ Yardım" => MenuCommand.Help,
        _ => MenuCommand.Unknown
    };
}
