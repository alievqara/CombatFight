using CombatFight.Application.Features.Economy;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.UnitTests;

public sealed class EconomyServiceTests
{
    [Fact]
    public void Shop_purchase_updates_gold_and_inventory()
    {
        var player = StarterAccountFactory.Create(1, "Buyer", CharacterType.Eagle);
        var initialCount = player.InventoryItems.Count;

        var result = new ShopService().Buy(player, "sword");

        Assert.True(result.Success);
        Assert.Equal(200, player.Gold);
        Assert.Equal(initialCount + 1, player.InventoryItems.Count);
    }

    [Fact]
    public void Daily_reward_can_only_be_claimed_once_per_day()
    {
        var player = StarterAccountFactory.Create(1, "Rewarded", CharacterType.Dragon);
        var rewards = new RewardService();

        Assert.True(rewards.ClaimDaily(player).Success);
        Assert.False(rewards.ClaimDaily(player).Success);
    }
}
