using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
namespace CombatFight.Application.Features.Friends;
public interface IFriendshipStore
{
    Task<bool> IsBlockedEitherAsync(Guid first, Guid second, CancellationToken ct = default);
    Task<bool> AreFriendsAsync(Guid first, Guid second, CancellationToken ct = default);
    Task<FriendRequest?> FindPendingAsync(Guid first, Guid second, CancellationToken ct = default);
    Task AddRequestAsync(FriendRequest request, CancellationToken ct = default);
    Task<FriendRequest?> GetRequestAsync(Guid requestId, CancellationToken ct = default);
    Task AcceptAsync(FriendRequest request, CancellationToken ct = default);
    Task SetRequestStatusAsync(Guid requestId, FriendRequestStatus status, CancellationToken ct = default);
    Task RemoveFriendshipAsync(Guid first, Guid second, CancellationToken ct = default);
    Task BlockAsync(Guid blocker, Guid blocked, CancellationToken ct = default);
    Task UnblockAsync(Guid blocker, Guid blocked, CancellationToken ct = default);
    Task<IReadOnlyCollection<Guid>> GetFriendIdsAsync(Guid playerId, CancellationToken ct = default);
    Task<IReadOnlyCollection<FriendRequest>> GetIncomingAsync(Guid playerId, CancellationToken ct = default);
    Task<IReadOnlyCollection<FriendRequest>> GetSentAsync(Guid playerId, CancellationToken ct = default);
    Task<IReadOnlyCollection<Guid>> GetBlockedIdsAsync(Guid playerId, CancellationToken ct = default);
}