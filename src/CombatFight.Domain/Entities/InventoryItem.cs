namespace CombatFight.Domain.Entities;

public sealed class InventoryItem
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Guid ItemId { get; set; }
    public Item Item { get; set; } = new();
    public int Quantity { get; set; } = 1;
    public bool IsEquipped { get; set; }
}
