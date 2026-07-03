using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Services;

public interface IPlayerService
{
    Task<Player?> GetByTelegramIdAsync(long telegramId, CancellationToken cancellationToken = default);
    Task<Player?> GetByNicknameAsync(string nickname, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);
    Task<Player> CreateAsync(long telegramId, string username, CharacterType avatar, string languageCode = "en", CancellationToken cancellationToken = default);
    Task SaveAsync(Player player, CancellationToken cancellationToken = default);
    Task TouchActiveAsync(long telegramId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<int> CountActiveSinceAsync(DateTime sinceUtc, CancellationToken cancellationToken = default);
}