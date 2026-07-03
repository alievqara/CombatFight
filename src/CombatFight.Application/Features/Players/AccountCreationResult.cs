using CombatFight.Domain.Entities;

namespace CombatFight.Application.Features.Players;

public sealed record AccountCreationResult(
    bool Success,
    RegistrationStep Step,
    string? Error = null,
    Player? Player = null);
