namespace CombatFight.Domain.Rules;

public static class DamageCalculator
{
    public static int Calculate(int atk, int def)
    {
        var dmg = atk - def;
        return dmg < 0 ? 0 : dmg;
    }
}
