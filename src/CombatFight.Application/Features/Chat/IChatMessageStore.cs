using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Chat;
public interface IChatMessageStore { Task SaveAsync(GlobalChatMessage message,CancellationToken ct=default); }