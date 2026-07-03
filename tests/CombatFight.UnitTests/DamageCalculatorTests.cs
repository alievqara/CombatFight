using CombatFight.Domain.Rules;

namespace CombatFight.UnitTests;

public sealed class DamageCalculatorTests
{
    [Theory]
    [InlineData(30, 10, 20)]
    [InlineData(10, 30, 0)]
    [InlineData(10, 10, 0)]
    public void Damage_never_drops_below_zero(int attack, int defense, int expected)
    {
        Assert.Equal(expected, DamageCalculator.Calculate(attack, defense));
    }
}
