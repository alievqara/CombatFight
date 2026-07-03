using CombatFight.Application.Features.Arena;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.UnitTests;
public sealed class ArenaInvitationTests
{
    [Fact]
    public void Online_presence_and_duel_invitation_work()
    {
        var presence = new PresenceService(); presence.MarkOnline(1); presence.MarkOnline(2);
        var one = StarterAccountFactory.Create(1, "One", CharacterType.Wolf);
        var two = StarterAccountFactory.Create(2, "Two", CharacterType.Bear);
        var invites = new DuelInvitationService();
        Assert.Equal(2, presence.GetOnlineIds().Count);
        Assert.True(invites.Invite(one, two).Success);
        Assert.NotNull(invites.GetPending(2));
        Assert.NotNull(invites.Accept(2));
        Assert.Null(invites.GetPending(2));
    }
}
