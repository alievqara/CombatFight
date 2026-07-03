using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Features.Economy;

public sealed class ShopService
{
    private readonly object _sync = new();
    public FeatureResult Buy(Player player, string offer)
    {
        lock (_sync)
        {
            return offer switch
            {
                "sword" => BuyItem(player, "Iron Sword", "⚔", ItemCategory.Weapon, EquipmentSlot.Weapon, 300, attack: 10),
                "armor" => BuyItem(player, "Iron Armor", "🛡", ItemCategory.Armor, EquipmentSlot.Armor, 350, defense: 7, health: 20),
                "potion" => BuyItem(player, "Health Potion", "🧪", ItemCategory.Consumable, null, 50),
                "pet" => BuyPet(player),
                "mount" => BuyMount(player),
                "vip" => BuyVip(player),
                _ => new(false, "Unknown shop offer.")
            };
        }
    }

    private static FeatureResult BuyItem(Player p, string name, string icon, ItemCategory category,
        EquipmentSlot? slot, int price, int attack = 0, int defense = 0, int health = 0)
    {
        if (p.Gold < price) return new(false, "Not enough Gold.");
        p.Gold -= price;
        var existing = p.InventoryItems.FirstOrDefault(x => x.Item.Name == name && category == ItemCategory.Consumable);
        if (existing is not null) existing.Quantity++;
        else
        {
            var item = new Item { Id = Guid.NewGuid(), Name = name, Icon = icon, Category = category,
                Slot = slot, Rarity = ItemRarity.Common, AttackBonus = attack, DefenseBonus = defense,
                HealthBonus = health, Price = price };
            var equipped = slot is not null && !p.InventoryItems.Any(x => x.IsEquipped && x.Item.Slot == slot);
            p.InventoryItems.Add(new InventoryItem { Id = Guid.NewGuid(), PlayerId = p.Id, ItemId = item.Id,
                Item = item, Quantity = 1, IsEquipped = equipped });
        }
        return new(true, $"✅ Purchased {name}. Remaining Gold: {p.Gold}");
    }

    private static FeatureResult BuyPet(Player p)
    {
        if (p.ActivePet is not null) return new(false, $"Active pet: {p.ActivePet}");
        if (p.Gold < 500) return new(false, "Wolf Cub costs 500 Gold.");
        p.Gold -= 500; p.ActivePet = "Wolf Cub";
        return new(true, "🐾 Wolf Cub activated! +2 battle damage.");
    }
    private static FeatureResult BuyMount(Player p)
    {
        if (p.ActiveMount is not null) return new(false, $"Active mount: {p.ActiveMount}");
        if (p.Gold < 800) return new(false, "Horse costs 800 Gold.");
        p.Gold -= 800; p.ActiveMount = "Horse";
        return new(true, "🐎 Horse activated! +2 battle speed.");
    }
    private static FeatureResult BuyVip(Player p)
    {
        if (p.IsVip) return new(false, "VIP is already active.");
        if (p.Gems < 25) return new(false, "VIP Preview costs 25 Gems.");
        p.Gems -= 25; p.IsVip = true;
        return new(true, "💎 VIP active: +50% Arena Gold and XP.");
    }
}
