using CombatFight.Application.Services;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.Persistence.Repositories;

public sealed class PlayerService : IPlayerService
{
    private readonly PlayerRepository _repository;
    public PlayerService(PlayerRepository repository) => _repository = repository;
    public Task<Player?> GetByTelegramIdAsync(long id, CancellationToken ct = default) => _repository.GetByTelegramIdAsync(id, ct);
    public Task<Player?> GetByNicknameAsync(string nickname, CancellationToken ct = default) => _repository.GetByNicknameAsync(nickname, ct);
    public Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken ct = default) => _repository.GetAllAsync(ct);
    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default) => _repository.UsernameExistsAsync(username, ct);
    public Task<Player> CreateAsync(long id, string username, CharacterType avatar, string languageCode = "en", CancellationToken ct = default) =>
        _repository.AddAsync(StarterAccountFactory.Create(id, username, avatar, languageCode), ct);
    public Task SaveAsync(Player player, CancellationToken ct = default) => _repository.SaveAsync(player, ct);
    public Task TouchActiveAsync(long id, CancellationToken ct = default) => _repository.TouchActiveAsync(id, ct);
    public Task<int> CountAsync(CancellationToken ct = default) => _repository.CountAsync(ct);
    public Task<int> CountActiveSinceAsync(DateTime sinceUtc, CancellationToken ct = default) => _repository.CountActiveSinceAsync(sinceUtc, ct);
}