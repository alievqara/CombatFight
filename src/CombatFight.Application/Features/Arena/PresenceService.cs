using System.Collections.Concurrent;

namespace CombatFight.Application.Features.Arena;

public sealed class PresenceService
{
    private readonly ConcurrentDictionary<long, DateTime> _lastSeen = new();
    private static readonly TimeSpan OnlineWindow = TimeSpan.FromMinutes(10);
    public void MarkOnline(long playerId) => _lastSeen[playerId] = DateTime.UtcNow;
    public bool IsOnline(long playerId) => _lastSeen.TryGetValue(playerId, out var seen) && DateTime.UtcNow - seen <= OnlineWindow;
    public IReadOnlyCollection<long> GetOnlineIds() => _lastSeen.Where(x => DateTime.UtcNow - x.Value <= OnlineWindow).Select(x => x.Key).ToArray();
}
