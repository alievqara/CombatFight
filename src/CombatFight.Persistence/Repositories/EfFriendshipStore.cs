using CombatFight.Application.Features.Friends;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CombatFight.Persistence.Repositories;

public sealed class EfFriendshipStore : IFriendshipStore
{
    private readonly IDbContextFactory<CombatFightDbContext> _factory;
    public EfFriendshipStore(IDbContextFactory<CombatFightDbContext> factory) => _factory = factory;

    public async Task<bool> IsBlockedEitherAsync(Guid first, Guid second, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.BlockedPlayers.AnyAsync(x => (x.BlockerPlayerId == first && x.BlockedPlayerId == second) || (x.BlockerPlayerId == second && x.BlockedPlayerId == first), ct); }
    public async Task<bool> AreFriendsAsync(Guid first, Guid second, CancellationToken ct = default)
    { var pair = Pair(first, second); await using var db = await _factory.CreateDbContextAsync(ct); return await db.Friendships.AnyAsync(x => x.PlayerOneId == pair.One && x.PlayerTwoId == pair.Two, ct); }
    public async Task<FriendRequest?> FindPendingAsync(Guid first, Guid second, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.FriendRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Status == FriendRequestStatus.Pending && ((x.SenderPlayerId == first && x.ReceiverPlayerId == second) || (x.SenderPlayerId == second && x.ReceiverPlayerId == first)), ct); }
    public async Task AddRequestAsync(FriendRequest request, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); db.FriendRequests.Add(request); await db.SaveChangesAsync(ct); }
    public async Task<FriendRequest?> GetRequestAsync(Guid requestId, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.FriendRequests.AsNoTracking().SingleOrDefaultAsync(x => x.Id == requestId, ct); }
    public async Task AcceptAsync(FriendRequest request, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var entity = await db.FriendRequests.SingleAsync(x => x.Id == request.Id, ct);
        entity.Status = FriendRequestStatus.Accepted; entity.RespondedAtUtc = DateTime.UtcNow;
        var pair = Pair(request.SenderPlayerId, request.ReceiverPlayerId);
        if (!await db.Friendships.AnyAsync(x => x.PlayerOneId == pair.One && x.PlayerTwoId == pair.Two, ct)) db.Friendships.Add(new Friendship { PlayerOneId = pair.One, PlayerTwoId = pair.Two });
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }
    public async Task SetRequestStatusAsync(Guid requestId, FriendRequestStatus status, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); await db.FriendRequests.Where(x => x.Id == requestId).ExecuteUpdateAsync(x => x.SetProperty(r => r.Status, status).SetProperty(r => r.RespondedAtUtc, DateTime.UtcNow), ct); }
    public async Task RemoveFriendshipAsync(Guid first, Guid second, CancellationToken ct = default)
    { var pair = Pair(first, second); await using var db = await _factory.CreateDbContextAsync(ct); await db.Friendships.Where(x => x.PlayerOneId == pair.One && x.PlayerTwoId == pair.Two).ExecuteDeleteAsync(ct); }
    public async Task BlockAsync(Guid blocker, Guid blocked, CancellationToken ct = default)
    {
        await using var db = await _factory.CreateDbContextAsync(ct); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var pair = Pair(blocker, blocked);
        await db.Friendships.Where(x => x.PlayerOneId == pair.One && x.PlayerTwoId == pair.Two).ExecuteDeleteAsync(ct);
        await db.FriendRequests.Where(x => x.Status == FriendRequestStatus.Pending && ((x.SenderPlayerId == blocker && x.ReceiverPlayerId == blocked) || (x.SenderPlayerId == blocked && x.ReceiverPlayerId == blocker)))
            .ExecuteUpdateAsync(x => x.SetProperty(r => r.Status, FriendRequestStatus.Cancelled).SetProperty(r => r.RespondedAtUtc, DateTime.UtcNow), ct);
        if (!await db.BlockedPlayers.AnyAsync(x => x.BlockerPlayerId == blocker && x.BlockedPlayerId == blocked, ct)) db.BlockedPlayers.Add(new BlockedPlayer { BlockerPlayerId = blocker, BlockedPlayerId = blocked });
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }
    public async Task UnblockAsync(Guid blocker, Guid blocked, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); await db.BlockedPlayers.Where(x => x.BlockerPlayerId == blocker && x.BlockedPlayerId == blocked).ExecuteDeleteAsync(ct); }
    public async Task<IReadOnlyCollection<Guid>> GetFriendIdsAsync(Guid playerId, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.Friendships.AsNoTracking().Where(x => x.PlayerOneId == playerId || x.PlayerTwoId == playerId).Select(x => x.PlayerOneId == playerId ? x.PlayerTwoId : x.PlayerOneId).ToArrayAsync(ct); }
    public async Task<IReadOnlyCollection<FriendRequest>> GetIncomingAsync(Guid playerId, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.FriendRequests.AsNoTracking().Where(x => x.ReceiverPlayerId == playerId && x.Status == FriendRequestStatus.Pending).OrderByDescending(x => x.CreatedAtUtc).ToArrayAsync(ct); }
    public async Task<IReadOnlyCollection<FriendRequest>> GetSentAsync(Guid playerId, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.FriendRequests.AsNoTracking().Where(x => x.SenderPlayerId == playerId && x.Status == FriendRequestStatus.Pending).OrderByDescending(x => x.CreatedAtUtc).ToArrayAsync(ct); }
    public async Task<IReadOnlyCollection<Guid>> GetBlockedIdsAsync(Guid playerId, CancellationToken ct = default)
    { await using var db = await _factory.CreateDbContextAsync(ct); return await db.BlockedPlayers.AsNoTracking().Where(x => x.BlockerPlayerId == playerId).Select(x => x.BlockedPlayerId).ToArrayAsync(ct); }
    private static (Guid One, Guid Two) Pair(Guid first, Guid second) => first.CompareTo(second) < 0 ? (first, second) : (second, first);
}