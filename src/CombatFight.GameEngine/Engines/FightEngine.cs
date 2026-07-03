using CombatFight.Domain.Entities;

namespace CombatFight.GameEngine.Engines;

public class FightEngine
{
    public string StartFight(Fighter fighterA, Fighter fighterB)
    {
        int powerA = fighterA.Damage + fighterA.Speed;
        int powerB = fighterB.Damage + fighterB.Speed;

        return powerA > powerB
            ? $"{fighterA.Name} won the fight!"
            : $"{fighterB.Name} won the fight!";
    }
}
