using CombatFight.Domain.Enums;

namespace CombatFight.Domain.Entities;

public sealed class Item
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ItemCategory Category { get; set; }
    public ItemRarity Rarity { get; set; }
    public EquipmentSlot? Slot { get; set; }
    public int AttackBonus { get; set; }
    public int DefenseBonus { get; set; }
    public int HealthBonus { get; set; }
    public int SpeedBonus { get; set; }
    public int CriticalChanceBonus { get; set; }
    public int Price { get; set; }
    public string Icon { get; set; } = "📦";
}
