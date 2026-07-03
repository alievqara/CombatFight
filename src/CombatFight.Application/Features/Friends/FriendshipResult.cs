using CombatFight.Domain.Entities;
namespace CombatFight.Application.Features.Friends;
public sealed record FriendshipResult(bool Success, string Key, Player? OtherPlayer = null, FriendRequest? Request = null);
public sealed record FriendView(Player Player, bool IsOnline);