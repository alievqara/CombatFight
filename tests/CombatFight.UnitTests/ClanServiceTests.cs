using CombatFight.Application.Features.Clans;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.UnitTests;

public sealed class ClanServiceTests
{
    [Fact]
    public void Players_can_create_join_and_leave_clan()
    {
        var owner = StarterAccountFactory.Create(1, "Owner", CharacterType.Lion);
        var member = StarterAccountFactory.Create(2, "Member", CharacterType.Wolf);
        var clans = new ClanService();

        Assert.True(clans.Create(owner, "Night Wolves").Success);
        Assert.True(clans.Join(member, "night wolves").Success);
        Assert.Equal(2, clans.GetFor(owner)!.MemberIds.Count);
        Assert.True(clans.Leave(member).Success);
        Assert.Null(member.ClanName);
    }
}
