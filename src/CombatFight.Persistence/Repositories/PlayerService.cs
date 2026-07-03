using CombatFight.Application.Services;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;

namespace CombatFight.Persistence.Repositories;

public sealed class PlayerService : IPlayerService
{
    private readonly PlayerRepository _repository;
    public PlayerService(PlayerRepository repository) => _repository = repository;
    public Task<Player?> GetByTelegramIdAsync(long id) => _repository.GetByTelegramIdAsync(id);
    public Task<IReadOnlyCollection<Player>> GetAllAsync() => _repository.GetAllAsync();
    public Task<bool> UsernameExistsAsync(string username) => _repository.UsernameExistsAsync(username);
    public Task<Player> CreateAsync(long id, string username, CharacterType avatar) =>
        _repository.AddAsync(StarterAccountFactory.Create(id, username, avatar));
    public Task SaveAsync(Player player) => _repository.SaveAsync(player);
}
