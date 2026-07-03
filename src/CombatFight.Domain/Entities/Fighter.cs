namespace CombatFight.Domain.Entities;

public class Fighter
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Health { get; set; }

    public int Damage { get; set; }

    public int Defense { get; set; }

    public int Speed { get; set; }

    public int CriticalChance { get; set; }
}
