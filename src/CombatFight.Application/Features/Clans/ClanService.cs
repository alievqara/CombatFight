using CombatFight.Domain.Entities;

namespace CombatFight.Application.Features.Clans;

public sealed class ClanService
{
    private readonly Dictionary<string, Clan> _clans = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _sync = new();

    public ClanResult Create(Player player, string name)
    {
        name = name.Trim();
        if (name.Length is < 3 or > 20 || !name.All(x => char.IsLetterOrDigit(x) || x is ' ' or '_'))
            return new(false, "Clan name must be 3-20 letters, numbers, spaces or underscore.");
        lock (_sync)
        {
            if (player.ClanName is not null) return new(false, "You are already in a clan.");
            if (_clans.ContainsKey(name)) return new(false, "This clan name is already taken.");
            var clan = new Clan { Name = name, OwnerTelegramId = player.TelegramId, MemberIds = [player.TelegramId] };
            _clans[name] = clan;
            player.ClanName = clan.Name;
            return new(true, $"✅ Clan {clan.Name} created!", clan);
        }
    }

    public ClanResult Join(Player player, string name)
    {
        lock (_sync)
        {
            if (player.ClanName is not null) return new(false, "Leave your current clan first.");
            if (!_clans.TryGetValue(name.Trim(), out var clan)) return new(false, "Clan not found.");
            if (clan.MemberIds.Count >= 100) return new(false, "This clan is full.");
            clan.MemberIds.Add(player.TelegramId);
            player.ClanName = clan.Name;
            return new(true, $"✅ You joined {clan.Name}.", clan);
        }
    }

    public ClanResult Leave(Player player)
    {
        lock (_sync)
        {
            if (player.ClanName is null || !_clans.TryGetValue(player.ClanName, out var clan))
                return new(false, "You are not in a clan.");
            clan.MemberIds.Remove(player.TelegramId);
            player.ClanName = null;
            if (clan.MemberIds.Count == 0) _clans.Remove(clan.Name);
            else if (clan.OwnerTelegramId == player.TelegramId) clan.OwnerTelegramId = clan.MemberIds.First();
            return new(true, "You left the clan.");
        }
    }

    public Clan? GetFor(Player player)
    {
        lock (_sync) return player.ClanName is not null && _clans.TryGetValue(player.ClanName, out var clan) ? clan : null;
    }

    public IReadOnlyCollection<Clan> GetRankings()
    {
        lock (_sync) return _clans.Values.OrderByDescending(x => x.Score).ThenByDescending(x => x.MemberIds.Count).ToArray();
    }
}
