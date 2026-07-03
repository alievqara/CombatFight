using CombatFight.Application.Features.Chat;
namespace CombatFight.UnitTests;
public sealed class GlobalChatServiceTests
{
    [Fact]
    public void Only_joined_players_are_room_members()
    {
        var chat = new GlobalChatService(); chat.Join(1); chat.Join(2);
        Assert.DoesNotContain(3L, chat.GetMemberIds());
        Assert.True(chat.Leave(2));
        Assert.Single(chat.GetMemberIds());
    }
}
