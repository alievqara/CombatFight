using CombatFight.Application.Features.Economy;
using CombatFight.Domain.Enums;
using CombatFight.Persistence.Repositories;
namespace CombatFight.UnitTests;
public sealed class GiftServiceTests
{
    [Fact]
    public async Task Gold_gift_moves_balance_by_nickname()
    {
        var players = new PlayerService(new PlayerRepository());
        var sender = await players.CreateAsync(1, "Sender", CharacterType.Lion);
        var recipient = await players.CreateAsync(2, "Receiver", CharacterType.Wolf);
        var result = await new GiftService(players).SendGoldAsync(sender, "receiver", 200);
        Assert.True(result.Success); Assert.Equal(300, sender.Gold); Assert.Equal(700, recipient.Gold);
    }
}
