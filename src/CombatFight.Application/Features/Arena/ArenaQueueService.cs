namespace CombatFight.Application.Features.Arena;

public sealed class ArenaQueueService
{
    private readonly Queue<long> _queue = new();
    private readonly HashSet<long> _waiting = [];
    private readonly object _lock = new();

    public (long PlayerOne, long PlayerTwo)? Join(long userId)
    {
        lock (_lock)
        {
            if (_waiting.Contains(userId))
                return null;

            if (_queue.TryDequeue(out var opponent))
            {
                _waiting.Remove(opponent);
                return (opponent, userId);
            }

            _queue.Enqueue(userId);
            _waiting.Add(userId);
            return null;
        }
    }

    public bool IsWaiting(long userId)
    {
        lock (_lock)
            return _waiting.Contains(userId);
    }
}
