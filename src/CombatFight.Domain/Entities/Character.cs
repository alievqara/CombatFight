using CombatFight.Domain.Enums;
namespace CombatFight.Domain.Entities;
public sealed class Character
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CharacterType Type { get; set; }
    public FighterClass FighterClass { get; set; }
    public int Level { get; set; } = 1;
    public int Health { get; set; }
    public int Damage { get; set; }
    public int Defense { get; set; }
    public int Speed { get; set; }
    public int CriticalChance { get; set; }
    public int DodgeChance { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string Icon => Type switch { CharacterType.Wolf => "🐺", CharacterType.Lion => "🦁", CharacterType.Bear => "🐻", CharacterType.Eagle => "🦅", CharacterType.Dragon => "🐉", _ => "⚔" };
}