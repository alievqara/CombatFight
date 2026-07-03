using CombatFight.Application.Features.Clans;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class GameMenuHandler
{
    private readonly IPlayerService _players;
    private readonly ShopService _shop;
    private readonly RewardService _rewards;
    private readonly ClanService _clans;
    public GameMenuHandler(IPlayerService players, ShopService shop, RewardService rewards, ClanService clans)
    { _players = players; _shop = shop; _rewards = rewards; _clans = clans; }

    public async Task HandleMenuAsync(MenuCommand command, ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) { await bot.SendMessage(message.Chat.Id, "Send /start first.", cancellationToken: token); return; }
        switch (command)
        {
            case MenuCommand.Shop: await bot.SendMessage(message.Chat.Id, $"🛒 SHOP · Gold: {player.Gold}", replyMarkup: FeatureKeyboards.Shop(), cancellationToken: token); break;
            case MenuCommand.Premium: await bot.SendMessage(message.Chat.Id, player.IsVip ? "💎 VIP active: +50% Arena rewards." : $"💎 VIP Preview · 25 Gems · Balance: {player.Gems}", replyMarkup: FeatureKeyboards.Premium(), cancellationToken: token); break;
            case MenuCommand.Rankings: await ShowRankings(bot, message.Chat.Id, token); break;
            case MenuCommand.Quests:
                player.RefreshDailyCounters();
                await bot.SendMessage(message.Chat.Id, $"📜 DAILY QUEST{Environment.NewLine}Win 3 Arena fights: {player.DailyWins}/3{Environment.NewLine}Reward: 600 Gold + 300 XP", replyMarkup: FeatureKeyboards.Quest(), cancellationToken: token); break;
            case MenuCommand.Pets: await bot.SendMessage(message.Chat.Id, player.ActivePet is null ? "🐾 Wolf Cub · 500 Gold · +2 Damage" : $"🐾 Active: {player.ActivePet}", replyMarkup: FeatureKeyboards.Pet(), cancellationToken: token); break;
            case MenuCommand.Mounts: await bot.SendMessage(message.Chat.Id, player.ActiveMount is null ? "🐎 Horse · 800 Gold · +2 Speed" : $"🐎 Active: {player.ActiveMount}", replyMarkup: FeatureKeyboards.Mount(), cancellationToken: token); break;
            case MenuCommand.Rewards: await bot.SendMessage(message.Chat.Id, $"🎁 REWARDS · Gold: {player.Gold}", replyMarkup: FeatureKeyboards.Rewards(), cancellationToken: token); break;
            case MenuCommand.Language: await bot.SendMessage(message.Chat.Id, "Choose language / Dil seçin / Dil seçin:", replyMarkup: LanguageKeyboard.Get(), cancellationToken: token); break;
            case MenuCommand.Settings:
                await bot.SendMessage(message.Chat.Id, $"⚙ SETTINGS{Environment.NewLine}Language: {player.LanguageCode.ToUpperInvariant()}{Environment.NewLine}Duel invites: {(player.AllowDuelInvites ? "On" : "Off")}{Environment.NewLine}Chat notifications: {(player.ChatNotifications ? "On" : "Off")}{Environment.NewLine}VIP: {(player.IsVip ? "Active" : "Inactive")}", replyMarkup: FeatureKeyboards.Settings(), cancellationToken: token); break;
            case MenuCommand.Help: await bot.SendMessage(message.Chat.Id, Help(player.LanguageCode), cancellationToken: token); break;
        }
    }

    public async Task<bool> HandleActionAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return false;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        if (player is null) return false;
        FeatureResult? result = message.Text switch
        {
            "🗡 Buy Iron Sword - 300" => _shop.Buy(player, "sword"),
            "🛡 Buy Iron Armor - 350" => _shop.Buy(player, "armor"),
            "🧪 Buy Potion - 50" => _shop.Buy(player, "potion"),
            "🐺 Buy Wolf Cub - 500" => _shop.Buy(player, "pet"),
            "🐎 Buy Horse - 800" => _shop.Buy(player, "mount"),
            "💎 Activate VIP - 25 Gems" => _shop.Buy(player, "vip"),
            "✅ Claim Quest" => _rewards.ClaimDailyQuest(player),
            "🎁 Claim Daily Reward" => _rewards.ClaimDaily(player),
            _ => null
        };
        if (result is not null) { await bot.SendMessage(message.Chat.Id, result.Message, cancellationToken: token); return true; }
        if (message.Text == "🌍 Change Language") { await bot.SendMessage(message.Chat.Id, "Choose language:", replyMarkup: LanguageKeyboard.Get(), cancellationToken: token); return true; }
        if (message.Text == "⚔ Toggle Duel Invites") { player.AllowDuelInvites = !player.AllowDuelInvites; await bot.SendMessage(message.Chat.Id, $"Duel invitations: {(player.AllowDuelInvites ? "On" : "Off")}", replyMarkup: FeatureKeyboards.Settings(), cancellationToken: token); return true; }
        if (message.Text == "🔔 Toggle Chat Notifications") { player.ChatNotifications = !player.ChatNotifications; await bot.SendMessage(message.Chat.Id, $"Chat notifications: {(player.ChatNotifications ? "On" : "Off")}", replyMarkup: FeatureKeyboards.Settings(), cancellationToken: token); return true; }
        if (message.Text is "🇦🇿 Azərbaycanca" or "🇹🇷 Türkçe" or "🇬🇧 English")
        {
            player.LanguageCode = message.Text.StartsWith("🇦🇿") ? "az" : message.Text.StartsWith("🇹🇷") ? "tr" : "en";
            var confirmation = player.LanguageCode switch { "az" => "✅ Dil Azərbaycanca olaraq dəyişdirildi.", "tr" => "✅ Dil Türkçe olarak değiştirildi.", _ => "✅ Language changed to English." };
            await bot.SendMessage(message.Chat.Id, confirmation, replyMarkup: MainMenuKeyboard.Get(player.LanguageCode), cancellationToken: token); return true;
        }
        if (message.Text == "↩ Main Menu") { await bot.SendMessage(message.Chat.Id, "Main menu", replyMarkup: MainMenuKeyboard.Get(player.LanguageCode), cancellationToken: token); return true; }
        return false;
    }

    private async Task ShowRankings(ITelegramBotClient bot, long chatId, CancellationToken token)
    {
        var players = (await _players.GetAllAsync()).OrderByDescending(x => x.ArenaWins).ThenByDescending(x => x.Power).Take(10).ToArray();
        var lines = players.Select((x, i) => $"{i + 1}. {x.Username} · {x.ArenaWins}W · {x.Power} Power");
        var clans = _clans.GetRankings().Take(5).Select((x, i) => $"{i + 1}. {x.Name} · {x.MemberIds.Count} members");
        await bot.SendMessage(chatId, $"🏆 GLOBAL RANKINGS{Environment.NewLine}{string.Join(Environment.NewLine, lines)}{Environment.NewLine}{Environment.NewLine}👥 CLANS{Environment.NewLine}{string.Join(Environment.NewLine, clans)}", cancellationToken: token);
    }

    private static string Help(string language) => language switch
    {
        "az" => """
            ❓ KÖMƏK
            Arena: online oyunçu seçin və duel göndərin. Döyüşdə hücum və müdafiə zonasını seçib raundu təsdiqləyin. Global Chat yalnız otaq üzvlərinə açıqdır. Rewards bölməsindən nickname ilə Gold hədiyyə edə bilərsiniz. /exit chat-dan, /cancel giriş rejimindən çıxır.
            """,
        "tr" => """
            ❓ YARDIM
            Arena: çevrimiçi oyuncuyu seçip düello daveti gönderin. Savaşta saldırı ve savunma bölgesini seçip raundu onaylayın. Global Chat yalnız oda üyelerine açıktır. Rewards bölümünden nickname ile Gold gönderebilirsiniz. /exit sohbetten, /cancel giriş modundan çıkar.
            """,
        _ => """
            ❓ HELP
            Arena: select an online player and send a duel invitation. In battle choose attack and defense zones, then submit the round. Global Chat is visible only to room members. Rewards lets you send Gold by nickname. /exit leaves chat; /cancel cancels input mode.
            """
    };
}
