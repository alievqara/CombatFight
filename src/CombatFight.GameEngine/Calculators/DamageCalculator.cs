namespace CombatFight.GameEngine.Calculators;

public static class DamageCalculator
{
    public static int Calculate(int atk, int def)
    {
        return Math.Max(0, atk - def);
    }
}
