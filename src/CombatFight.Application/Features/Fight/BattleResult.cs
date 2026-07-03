namespace CombatFight.Application.Features.Fight;
public sealed record BattleResult(bool Success, bool Finished, bool Broadcast, string Message, long PlayerOneId, long PlayerTwoId);
