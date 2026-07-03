namespace CombatFight.Application.Features.Arena;
public sealed record DuelInvitation(long ChallengerId, long TargetId, DateTime CreatedUtc);
public sealed record DuelInviteResult(bool Success, string Message, DuelInvitation? Invitation = null);
