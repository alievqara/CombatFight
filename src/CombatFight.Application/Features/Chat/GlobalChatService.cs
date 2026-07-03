using System.Collections.Concurrent;

namespace CombatFight.Application.Features.Chat;

public sealed class GlobalChatService
{
    private readonly ConcurrentDictionary<long, byte> _members = new();
    private readonly ConcurrentDictionary<long, DateTime> _lastMessage = new();
    public bool Join(long id) => _members.TryAdd(id, 0);
    public bool Leave(long id) => _members.TryRemove(id, out _);
    public bool IsActive(long id) => _members.ContainsKey(id);
    public IReadOnlyCollection<long> GetMemberIds() => _members.Keys.ToArray();
    public bool CanSend(long id)
    {
        var now = DateTime.UtcNow;
        if (_lastMessage.TryGetValue(id, out var last) && now - last < TimeSpan.FromSeconds(2)) return false;
        _lastMessage[id] = now; return true;
    }
}
