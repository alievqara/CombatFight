using CombatFight.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CombatFight.Persistence.Repositories;

public sealed class PlayerRepository
{
    private readonly IDbContextFactory<CombatFightDbContext> _factory;
    public PlayerRepository(IDbContextFactory<CombatFightDbContext> factory) => _factory = factory;

    public async Task<Player?> GetByTelegramIdAsync(long telegramId, CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await Query(db).AsNoTracking().SingleOrDefaultAsync(x => x.TelegramId == telegramId, cancellationToken);
    }
    public async Task<Player?> GetByNicknameAsync(string nickname, CancellationToken cancellationToken = default)
    {
        var normalized = Player.NormalizeUsername(nickname);
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await Query(db).AsNoTracking().SingleOrDefaultAsync(x => x.NormalizedUsername == normalized, cancellationToken);
    }
    public async Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await Query(db).AsNoTracking().ToArrayAsync(cancellationToken);
    }
    public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalized = Player.NormalizeUsername(username);
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await db.Players.AnyAsync(x => x.NormalizedUsername == normalized, cancellationToken);
    }
    public async Task<Player> AddAsync(Player player, CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        db.Players.Add(player);
        foreach (var inventory in player.InventoryItems) db.Entry(inventory.Item).State = EntityState.Unchanged;
        await db.SaveChangesAsync(cancellationToken);
        return player;
    }
    public async Task SaveAsync(Player player, CancellationToken cancellationToken = default)
    {
        player.UpdatedAtUtc = DateTime.UtcNow;
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        db.Players.Update(player);
        await db.SaveChangesAsync(cancellationToken);
    }
    public async Task TouchActiveAsync(long telegramId, CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        await db.Players.Where(x => x.TelegramId == telegramId)
            .ExecuteUpdateAsync(x => x.SetProperty(p => p.LastActiveAtUtc, DateTime.UtcNow).SetProperty(p => p.UpdatedAtUtc, DateTime.UtcNow), cancellationToken);
    }
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await db.Players.CountAsync(cancellationToken);
    }
    public async Task<int> CountActiveSinceAsync(DateTime sinceUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await _factory.CreateDbContextAsync(cancellationToken);
        return await db.Players.CountAsync(x => x.LastActiveAtUtc >= sinceUtc, cancellationToken);
    }
    private static IQueryable<Player> Query(CombatFightDbContext db) => db.Players.Include(x => x.Characters).Include(x => x.InventoryItems).ThenInclude(x => x.Item);
}