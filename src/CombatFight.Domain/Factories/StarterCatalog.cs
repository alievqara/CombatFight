using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Factories;
public static class StarterCatalog
{
    public static readonly Guid TrainingSwordId=Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid LeatherArmorId=Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid HealthPotionId=Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static Item[] Items()=>
    [
        new(){Id=TrainingSwordId,Code="starter_sword",Name="Training Sword",NameKey="item.starter_sword.name",DescriptionKey="item.starter_sword.description",Icon="🗡",Category=ItemCategory.Weapon,Rarity=ItemRarity.Common,Slot=EquipmentSlot.Weapon,AttackBonus=5,IsActive=true},
        new(){Id=LeatherArmorId,Code="starter_armor",Name="Leather Armor",NameKey="item.starter_armor.name",DescriptionKey="item.starter_armor.description",Icon="🥋",Category=ItemCategory.Armor,Rarity=ItemRarity.Common,Slot=EquipmentSlot.Armor,DefenseBonus=3,HealthBonus=10,IsActive=true},
        new(){Id=HealthPotionId,Code="small_health_potion",Name="Small Health Potion",NameKey="item.health_potion.name",DescriptionKey="item.health_potion.description",Icon="🧪",Category=ItemCategory.Consumable,Rarity=ItemRarity.Common,IsActive=true}
    ];
}