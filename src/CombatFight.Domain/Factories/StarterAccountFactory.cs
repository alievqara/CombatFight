using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Domain.Factories;

public static class StarterAccountFactory
{
    public static Player Create(long telegramId, string username, CharacterType avatar, string languageCode = "en")
    {
        var now = DateTime.UtcNow;
        var playerId = Guid.NewGuid();
        var character = CreateCharacter(playerId, username, avatar, now);
        var player = new Player
        {
            Id = playerId,
            TelegramId = telegramId,
            Username = username,
            NormalizedUsername = Player.NormalizeUsername(username),
            DisplayName = username,
            LanguageCode = languageCode,
            Gold = 500,
            Gems = 10,
            CurrentCharacterId = character.Id,
            CreatedAtUtc = now,
            LastActiveAtUtc = now,
            UpdatedAtUtc = now,
            Characters = [character]
        };
        player.InventoryItems =
        [
            CreateItem(playerId, StarterCatalog.TrainingSwordId, "starter_sword", "item.starter_sword.name", "item.starter_sword.description", "Training Sword", "🗡", ItemCategory.Weapon, EquipmentSlot.Weapon, attack: 5, equipped: true),
            CreateItem(playerId, StarterCatalog.LeatherArmorId, "starter_armor", "item.starter_armor.name", "item.starter_armor.description", "Leather Armor", "🥋", ItemCategory.Armor, EquipmentSlot.Armor, defense: 3, health: 10, equipped: true),
            CreateItem(playerId, StarterCatalog.HealthPotionId, "small_health_potion", "item.health_potion.name", "item.health_potion.description", "Small Health Potion", "🧪", ItemCategory.Consumable, quantity: 3)
        ];
        return player;
    }

    private static Character CreateCharacter(Guid playerId, string username, CharacterType avatar, DateTime now)
    {
        var stats = avatar switch
        {
            CharacterType.Wolf => (100, 18, 7, 16, 12, 10), CharacterType.Lion => (120, 17, 10, 10, 8, 5),
            CharacterType.Bear => (150, 14, 15, 6, 5, 2), CharacterType.Eagle => (90, 16, 6, 18, 14, 12),
            CharacterType.Dragon => (110, 15, 9, 8, 7, 4), _ => throw new ArgumentOutOfRangeException(nameof(avatar))
        };
        return new Character
        {
            Id = Guid.NewGuid(), PlayerId = playerId, Name = $"{username}'s {avatar}", Type = avatar,
            FighterClass = (FighterClass)(int)avatar, Health = stats.Item1, Damage = stats.Item2,
            Defense = stats.Item3, Speed = stats.Item4, CriticalChance = stats.Item5,
            DodgeChance = stats.Item6, IsActive = true, CreatedAtUtc = now
        };
    }

    private static InventoryItem CreateItem(Guid playerId, Guid itemId, string code, string nameKey, string descriptionKey,
        string name, string icon, ItemCategory category, EquipmentSlot? slot = null, int attack = 0,
        int defense = 0, int health = 0, int quantity = 1, bool equipped = false)
    {
        var now = DateTime.UtcNow;
        var item = new Item
        {
            Id = itemId, Code = code, NameKey = nameKey, DescriptionKey = descriptionKey,
            Name = name, Icon = icon, Category = category, Rarity = ItemRarity.Common, Slot = slot,
            AttackBonus = attack, DefenseBonus = defense, HealthBonus = health, IsActive = true
        };
        return new InventoryItem
        {
            Id = Guid.NewGuid(), PlayerId = playerId, ItemId = item.Id, Item = item,
            Quantity = quantity, IsEquipped = equipped, CreatedAtUtc = now, UpdatedAtUtc = now
        };
    }
}