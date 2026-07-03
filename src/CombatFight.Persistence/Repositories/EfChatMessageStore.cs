using CombatFight.Application.Features.Chat;
using CombatFight.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace CombatFight.Persistence.Repositories;
public sealed class EfChatMessageStore : IChatMessageStore
{
    private readonly IDbContextFactory<CombatFightDbContext> _factory;public EfChatMessageStore(IDbContextFactory<CombatFightDbContext> factory)=>_factory=factory;
    public async Task SaveAsync(GlobalChatMessage message,CancellationToken ct=default){await using var db=await _factory.CreateDbContextAsync(ct);db.GlobalChatMessages.Add(message);await db.SaveChangesAsync(ct);}
}