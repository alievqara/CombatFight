using CombatFight.Application.Services;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Features.Friends;

public sealed class FriendshipService
{
    private readonly IFriendshipStore _store;
    private readonly IPlayerService _players;
    public FriendshipService(IFriendshipStore store, IPlayerService players) { _store = store; _players = players; }

    public async Task<FriendshipResult> SendRequestAsync(Player sender, string nickname, string? message = null, CancellationToken ct = default)
    {
        var receiver = await _players.GetByNicknameAsync(nickname, ct);
        if (receiver is null) return new(false, "error.player_not_found");
        if (receiver.Id == sender.Id) return new(false, "friends.self_error");
        if (await _store.IsBlockedEitherAsync(sender.Id, receiver.Id, ct)) return new(false, "friends.block_error", receiver);
        if (await _store.AreFriendsAsync(sender.Id, receiver.Id, ct) || await _store.FindPendingAsync(sender.Id, receiver.Id, ct) is not null)
            return new(false, "friends.duplicate", receiver);
        var request = new FriendRequest { SenderPlayerId = sender.Id, ReceiverPlayerId = receiver.Id, Message = message, CreatedAtUtc = DateTime.UtcNow };
        await _store.AddRequestAsync(request, ct);
        return new(true, "friends.request_sent", receiver, request);
    }

    public async Task<FriendshipResult> AcceptAsync(Player receiver, Guid requestId, CancellationToken ct = default)
    {
        var request = await _store.GetRequestAsync(requestId, ct);
        if (request is null || request.ReceiverPlayerId != receiver.Id || request.Status != FriendRequestStatus.Pending) return new(false, "friends.request_invalid");
        if (await _store.IsBlockedEitherAsync(request.SenderPlayerId, request.ReceiverPlayerId, ct)) return new(false, "friends.block_error");
        await _store.AcceptAsync(request, ct);
        var sender = (await _players.GetAllAsync(ct)).FirstOrDefault(x => x.Id == request.SenderPlayerId);
        return new(true, "friends.accepted", sender, request);
    }

    public async Task<FriendshipResult> DeclineAsync(Player receiver, Guid requestId, CancellationToken ct = default)
    {
        var request = await _store.GetRequestAsync(requestId, ct);
        if (request is null || request.ReceiverPlayerId != receiver.Id || request.Status != FriendRequestStatus.Pending) return new(false, "friends.request_invalid");
        await _store.SetRequestStatusAsync(request.Id, FriendRequestStatus.Declined, ct);
        return new(true, "friends.declined", Request: request);
    }

    public async Task<FriendshipResult> RemoveAsync(Player player, string nickname, CancellationToken ct = default)
    {
        var other = await _players.GetByNicknameAsync(nickname, ct);
        if (other is null) return new(false, "error.player_not_found");
        if (!await _store.AreFriendsAsync(player.Id, other.Id, ct)) return new(false, "friends.not_friends", other);
        await _store.RemoveFriendshipAsync(player.Id, other.Id, ct);
        return new(true, "friends.removed", other);
    }

    public async Task<FriendshipResult> BlockAsync(Player player, string nickname, CancellationToken ct = default)
    {
        var other = await _players.GetByNicknameAsync(nickname, ct);
        if (other is null) return new(false, "error.player_not_found");
        if (other.Id == player.Id) return new(false, "friends.self_error");
        await _store.BlockAsync(player.Id, other.Id, ct);
        return new(true, "friends.blocked_ok", other);
    }

    public async Task<FriendshipResult> UnblockAsync(Player player, string nickname, CancellationToken ct = default)
    {
        var other = await _players.GetByNicknameAsync(nickname, ct);
        if (other is null) return new(false, "error.player_not_found");
        await _store.UnblockAsync(player.Id, other.Id, ct);
        return new(true, "friends.unblocked_ok", other);
    }

    public async Task<IReadOnlyCollection<Player>> GetFriendsAsync(Player player, CancellationToken ct = default)
    {
        var ids = await _store.GetFriendIdsAsync(player.Id, ct); var all = await _players.GetAllAsync(ct);
        return all.Where(x => ids.Contains(x.Id)).OrderBy(x => x.Username).ToArray();
    }
    public Task<IReadOnlyCollection<FriendRequest>> GetIncomingAsync(Player player, CancellationToken ct = default) => _store.GetIncomingAsync(player.Id, ct);
    public Task<IReadOnlyCollection<FriendRequest>> GetSentAsync(Player player, CancellationToken ct = default) => _store.GetSentAsync(player.Id, ct);
    public async Task<IReadOnlyCollection<Player>> GetBlockedAsync(Player player, CancellationToken ct = default)
    { var ids = await _store.GetBlockedIdsAsync(player.Id, ct); var all = await _players.GetAllAsync(ct); return all.Where(x => ids.Contains(x.Id)).ToArray(); }
    public Task<bool> AreFriendsAsync(Guid first, Guid second, CancellationToken ct = default) => _store.AreFriendsAsync(first, second, ct);
}