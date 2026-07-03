using System.Collections.Concurrent;
using CombatFight.Domain.Entities;

namespace CombatFight.Persistence.Repositories;

public sealed class PlayerRepository
{
    private readonly ConcurrentDictionary<long, Player> _players = new();
    private readonly ConcurrentDictionary<string, long> _usernames = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _writeLock = new();

    public Task<Player?> GetByTelegramIdAsync(long id)
    {
        _players.TryGetValue(id, out var player);
        return Task.FromResult(player);
    }

    public Task<IReadOnlyCollection<Player>> GetAllAsync() =>
        Task.FromResult<IReadOnlyCollection<Player>>(_players.Values.ToArray());

    public Task<bool> UsernameExistsAsync(string username) => Task.FromResult(_usernames.ContainsKey(username));

    public Task<Player> AddAsync(Player player)
    {
        lock (_writeLock)
        {
            if (_players.TryGetValue(player.TelegramId, out var existing)) return Task.FromResult(existing);
            if (!_usernames.TryAdd(player.Username, player.TelegramId))
                throw new InvalidOperationException("This nickname is already taken.");
            if (!_players.TryAdd(player.TelegramId, player))
            {
                _usernames.TryRemove(player.Username, out _);
                throw new InvalidOperationException("The player could not be created.");
            }
            return Task.FromResult(player);
        }
    }

    public Task SaveAsync(Player player)
    {
        _players[player.TelegramId] = player;
        return Task.CompletedTask;
    }
}
