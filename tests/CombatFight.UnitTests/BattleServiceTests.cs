using CombatFight.Application.Features.Fight;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.UnitTests;

public sealed class BattleServiceTests
{
    [Fact]
    public void Both_players_submit_zones_before_round_resolves()
    {
        var first = StarterAccountFactory.Create(1, "WolfOne", CharacterType.Wolf);
        var second = StarterAccountFactory.Create(2, "BearTwo", CharacterType.Bear);
        first.CurrentCharacter!.CriticalChance = 0; second.CurrentCharacter!.CriticalChance = 0;
        first.CurrentCharacter.DodgeChance = 0; second.CurrentCharacter.DodgeChance = 0;
        var battles = new BattleService();

        var started = battles.Start(first, second);
        Assert.True(started.Success);
        Assert.NotNull(started.Record);
        Assert.Equal(BattleStatus.Active, started.Record!.Status);
        battles.ChooseAttack(1, AttackZone.Body); battles.ChooseDefense(1, DefenseZone.Head);
        battles.ChooseAttack(2, AttackZone.Head); battles.ChooseDefense(2, DefenseZone.Body);
        var waiting = battles.Submit(1);
        var resolved = battles.Submit(2);

        Assert.False(waiting.Broadcast);
        Assert.True(resolved.Broadcast);
        Assert.Single(resolved.Record!.Rounds);
        Assert.Contains("ROUND 1", resolved.Message);
        var escaped = battles.Escape(2);
        Assert.True(escaped.Finished);
        Assert.Equal(BattleStatus.Completed, escaped.Record!.Status);
        Assert.Equal(first.Id, escaped.Record.WinnerPlayerId);
        Assert.Equal(1, first.ArenaWins);
    }

    [Fact]
    public void Player_cannot_submit_without_attack_and_defense()
    {
        var first = StarterAccountFactory.Create(1, "First", CharacterType.Lion);
        var second = StarterAccountFactory.Create(2, "Second", CharacterType.Eagle);
        var battles = new BattleService(); battles.Start(first, second);
        Assert.False(battles.Submit(1).Success);
    }
}
