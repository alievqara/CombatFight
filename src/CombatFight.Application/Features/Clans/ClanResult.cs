using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Clans;
public sealed record ClanResult(bool Success, string Message, Clan? Clan = null);
