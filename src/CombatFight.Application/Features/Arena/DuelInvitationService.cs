using System.Collections.Concurrent;
using CombatFight.Domain.Entities;

namespace CombatFight.Application.Features.Arena;

public sealed class DuelInvitationService
{
    private readonly ConcurrentDictionary<long, DuelInvitation> _byTarget = new();
    public DuelInviteResult Invite(Player challenger, Player target)
    {
        if (challenger.TelegramId == target.TelegramId) return new(false, "You cannot challenge yourself.");
        if (!target.AllowDuelInvites) return new(false, "This player has disabled duel invitations.");
        var invitation = new DuelInvitation(challenger.TelegramId, target.TelegramId, DateTime.UtcNow);
        if (!_byTarget.TryAdd(target.TelegramId, invitation)) return new(false, "This player already has a pending invitation.");
        return new(true, $"Duel invitation sent to {target.Username}.", invitation);
    }
    public DuelInvitation? GetPending(long targetId)
    {
        if (!_byTarget.TryGetValue(targetId, out var invite)) return null;
        if (DateTime.UtcNow - invite.CreatedUtc <= TimeSpan.FromMinutes(2)) return invite;
        _byTarget.TryRemove(targetId, out _); return null;
    }
    public DuelInvitation? Accept(long targetId) => _byTarget.TryRemove(targetId, out var invite) ? invite : null;
    public DuelInvitation? Decline(long targetId) => _byTarget.TryRemove(targetId, out var invite) ? invite : null;
    public void CancelFor(long playerId)
    {
        _byTarget.TryRemove(playerId, out _);
        foreach (var item in _byTarget.Where(x => x.Value.ChallengerId == playerId).ToArray()) _byTarget.TryRemove(item.Key, out _);
    }
}
