using CombatFight.Application.Features.Arena;

namespace CombatFight.UnitTests;

public sealed class ArenaQueueServiceTests
{
    [Fact]
    public void Second_player_is_matched_with_first_player()
    {
        var queue = new ArenaQueueService();

        var first = queue.Join(11);
        var match = queue.Join(22);

        Assert.Null(first);
        Assert.NotNull(match);
        Assert.Equal((11L, 22L), match!.Value);
        Assert.False(queue.IsWaiting(11));
        Assert.False(queue.IsWaiting(22));
    }

    [Fact]
    public void Same_player_cannot_fill_two_queue_slots()
    {
        var queue = new ArenaQueueService();

        queue.Join(11);
        var duplicate = queue.Join(11);

        Assert.Null(duplicate);
        Assert.True(queue.IsWaiting(11));
    }
}
