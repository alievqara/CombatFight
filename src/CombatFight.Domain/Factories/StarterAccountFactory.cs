using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Domain.Factories;

public static class StarterAccountFactory
{
    public static Player Create(long telegramId, string username, CharacterType avatar)
    {
        var playerId = Guid.NewGuid();
        var character = CreateCharacter(playerId, username, avatar);
        var player = new Player
        {
            Id = playerId,
            TelegramId = telegramId,
            Username = username,
            Gold = 500,
            Gems = 10,
            CurrentCharacterId = character.Id,
            Characters = [character]
        };

        player.InventoryItems =
        [
            CreateItem(playerId, "Training Sword", "🗡", ItemCategory.Weapon,
                EquipmentSlot.Weapon, attack: 5, equipped: true),
            CreateItem(playerId, "Leather Armor", "🥋", ItemCategory.Armor,
                EquipmentSlot.Armor, defense: 3, health: 10, equipped: true),
            CreateItem(playerId, "Small Health Potion", "🧪",
                ItemCategory.Consumable, quantity: 3)
        ];

        return player;
    }

    private static Character CreateCharacter(Guid playerId, string username, CharacterType avatar)
    {
        var stats = avatar switch
        {
            CharacterType.Wolf => (100, 18, 7, 16, 12, 10),
            CharacterType.Lion => (120, 17, 10, 10, 8, 5),
            CharacterType.Bear => (150, 14, 15, 6, 5, 2),
            CharacterType.Eagle => (90, 16, 6, 18, 14, 12),
            CharacterType.Dragon => (110, 15, 9, 8, 7, 4),
            _ => throw new ArgumentOutOfRangeException(nameof(avatar))
        };

        return new Character
        {
            Id = Guid.NewGuid(),
            PlayerId = playerId,
            Name = $"{username}'s {avatar}",
            Type = avatar,
            Health = stats.Item1,
            Damage = stats.Item2,
            Defense = stats.Item3,
            Speed = stats.Item4,
            CriticalChance = stats.Item5,
            DodgeChance = stats.Item6
        };
    }

    private static InventoryItem CreateItem(
        Guid playerId, string name, string icon, ItemCategory category,
        EquipmentSlot? slot = null, int attack = 0, int defense = 0,
        int health = 0, int quantity = 1, bool equipped = false)
    {
        var item = new Item
        {
            Id = Guid.NewGuid(), Name = name, Icon = icon, Category = category,
            Rarity = ItemRarity.Common, Slot = slot, AttackBonus = attack,
            DefenseBonus = defense, HealthBonus = health
        };

        return new InventoryItem
        {
            Id = Guid.NewGuid(), PlayerId = playerId, ItemId = item.Id,
            Item = item, Quantity = quantity, IsEquipped = equipped
        };
    }
}
