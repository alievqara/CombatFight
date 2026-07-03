using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Services;

public interface IPlayerService
{
    Task<Player?> GetByTelegramIdAsync(long telegramId);
    Task<IReadOnlyCollection<Player>> GetAllAsync();
    Task<bool> UsernameExistsAsync(string username);
    Task<Player> CreateAsync(long telegramId, string username, CharacterType avatar);
    Task SaveAsync(Player player);
}
