using CombatFight.Application.Services;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CombatFight.Infrastructure.Telegram.Handlers;

public sealed class ProfileHandler
{
    private readonly IPlayerService _players;
    public ProfileHandler(IPlayerService players) => _players = players;

    public async Task HandleAsync(ITelegramBotClient bot, Message message, CancellationToken token)
    {
        if (message.From is null) return;
        var player = await _players.GetByTelegramIdAsync(message.From.Id);
        var character = player?.CurrentCharacter;
        if (player is null || character is null)
        { await bot.SendMessage(message.Chat.Id, "Send /start to create a fighter.", cancellationToken: token); return; }
        var equipped = player.InventoryItems.Where(x => x.IsEquipped).ToArray();
        var hp = character.Health + equipped.Sum(x => x.Item.HealthBonus);
        var atk = character.Damage + equipped.Sum(x => x.Item.AttackBonus) + (player.ActivePet is null ? 0 : 2);
        var def = character.Defense + equipped.Sum(x => x.Item.DefenseBonus);
        var spd = character.Speed + equipped.Sum(x => x.Item.SpeedBonus) + (player.ActiveMount is null ? 0 : 2);
        var profile = $"""
            ╔══════════════════╗
                   👤 PROFILE
            ╚══════════════════╝
            {character.Icon} {player.Username} {(player.IsVip ? "💎 VIP" : "")}
            ⭐ Level {player.Level} · ⚡ XP {player.Experience}/{player.ExperienceToNextLevel}
            🪙 Gold {player.Gold} · 💎 Gems {player.Gems}
            💪 Power {player.Power}
            ❤️ HP {hp} · ⚔ ATK {atk} · 🛡 DEF {def} · 💨 SPD {spd}
            🏆 {player.ArenaRank} · {player.ArenaWins}W/{player.ArenaLosses}L
            👥 Clan: {player.ClanName ?? "None"}
            🐾 Pet: {player.ActivePet ?? "None"} · 🐎 Mount: {player.ActiveMount ?? "None"}
            🌍 Language: {player.LanguageCode.ToUpperInvariant()}
            """;
        await bot.SendMessage(message.Chat.Id, profile, cancellationToken: token);
    }
}
