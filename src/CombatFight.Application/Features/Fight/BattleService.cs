using System.Collections.Concurrent;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;

namespace CombatFight.Application.Features.Fight;

public sealed class BattleService
{
    private readonly ConcurrentDictionary<long, BattleSession> _sessions = new();

    public BattleResult Start(Player first, Player second)
    {
        if (first.CurrentCharacter is null || second.CurrentCharacter is null)
            return Result(false, true, false, "Both players need an active fighter.", first, second);
        if (_sessions.ContainsKey(first.TelegramId) || _sessions.ContainsKey(second.TelegramId))
            return Result(false, false, false, "One player is already fighting.", first, second);
        var session = new BattleSession(first, second, MaxHealth(first), MaxHealth(second));
        _sessions[first.TelegramId] = session; _sessions[second.TelegramId] = session;
        return Result(true, false, true, Status(session,
            "⚔ DUEL STARTED ⚔" + Environment.NewLine + "Choose one attack zone and one defense zone, then submit the round."), first, second, session.Record);
    }

    public bool IsInBattle(long id) => _sessions.ContainsKey(id);

    public BattleResult ChooseAttack(long id, AttackZone zone)
    {
        if (!TrySession(id, out var s, out var error)) return error!;
        lock (s.Sync)
        {
            var choice = Choice(s, id);
            if (choice.Submitted) return Private(s, id, false, "Round already submitted.");
            choice.Attack = zone;
            return Private(s, id, true, $"🎯 Attack target: {zone}. Defense: {choice.Defense?.ToString() ?? "not selected"}.");
        }
    }

    public BattleResult ChooseDefense(long id, DefenseZone zone)
    {
        if (!TrySession(id, out var s, out var error)) return error!;
        lock (s.Sync)
        {
            var choice = Choice(s, id);
            if (choice.Submitted) return Private(s, id, false, "Round already submitted.");
            choice.Defense = zone;
            return Private(s, id, true, $"🛡 Defense zone: {zone}. Attack: {choice.Attack?.ToString() ?? "not selected"}.");
        }
    }

    public BattleResult UsePotion(long id)
    {
        if (!TrySession(id, out var s, out var error)) return error!;
        lock (s.Sync)
        {
            var choice = Choice(s, id);
            if (choice.Submitted || choice.UsedPotion) return Private(s, id, false, "Potion unavailable this round.");
            var player = Player(s, id);
            var potion = player.InventoryItems.FirstOrDefault(x => x.Item.Category == ItemCategory.Consumable && x.Quantity > 0);
            if (potion is null) return Private(s, id, false, "You have no potion.");
            potion.Quantity--; if (potion.Quantity == 0) player.InventoryItems.Remove(potion);
            SetHealth(s, id, Math.Min(MaxHealth(player), Health(s, id) + 30));
            choice.UsedPotion = true;
            return Private(s, id, true, $"🧪 Potion used. HP: {Health(s, id)}/{MaxHealth(player)}");
        }
    }

    public BattleResult Submit(long id)
    {
        if (!TrySession(id, out var s, out var error)) return error!;
        lock (s.Sync)
        {
            var choice = Choice(s, id);
            if (choice.Attack is null || choice.Defense is null) return Private(s, id, false, "Select attack and defense zones first.");
            choice.Submitted = true;
            var other = id == s.First.TelegramId ? s.SecondChoice : s.FirstChoice;
            if (!other.Submitted) return Private(s, id, true, "✅ Round submitted. Waiting for opponent...");
            return ResolveRound(s);
        }
    }

    public BattleResult Escape(long id)
    {
        if (!TrySession(id, out var s, out var error)) return error!;
        lock (s.Sync)
        {
            var loser = Player(s, id); var winner = id == s.First.TelegramId ? s.Second : s.First;
            return Finish(s, winner, loser, $"🏃 {loser.Username} escaped.");
        }
    }

    private BattleResult ResolveRound(BattleSession s)
    {
        var firstDamage = CalculateDamage(s.First, s.Second, s.FirstChoice.Attack!.Value, s.SecondChoice.Defense!.Value);
        var secondDamage = CalculateDamage(s.Second, s.First, s.SecondChoice.Attack!.Value, s.FirstChoice.Defense!.Value);
        s.SecondHealth -= firstDamage.Damage; s.FirstHealth -= secondDamage.Damage;
        s.Record.Rounds.Add(new BattleRoundRecord { BattleId=s.Record.Id, RoundNumber=s.Round, PlayerOneAttackZone=s.FirstChoice.Attack.Value.ToString(), PlayerOneDefenseZone=s.FirstChoice.Defense!.Value.ToString(), PlayerTwoAttackZone=s.SecondChoice.Attack.Value.ToString(), PlayerTwoDefenseZone=s.SecondChoice.Defense!.Value.ToString(), PlayerOneDamage=firstDamage.Damage, PlayerTwoDamage=secondDamage.Damage, PlayerOneHealthAfter=Math.Max(0,s.FirstHealth), PlayerTwoHealthAfter=Math.Max(0,s.SecondHealth) });
        var log = $"ROUND {s.Round}" + Environment.NewLine +
            $"{s.First.Username} attacked {s.FirstChoice.Attack}: {firstDamage.Text}" + Environment.NewLine +
            $"{s.Second.Username} attacked {s.SecondChoice.Attack}: {secondDamage.Text}";

        if (s.FirstHealth <= 0 && s.SecondHealth <= 0) return FinishDraw(s, log);
        if (s.SecondHealth <= 0) return Finish(s, s.First, s.Second, log);
        if (s.FirstHealth <= 0) return Finish(s, s.Second, s.First, log);

        s.Round++; s.FirstChoice = new(); s.SecondChoice = new();
        return Result(true, false, true, Status(s, log + Environment.NewLine + Environment.NewLine + "Next round: choose attack and defense."), s.First, s.Second, s.Record);
    }

    private static DamageResult CalculateDamage(Player attacker, Player defender, AttackZone attackZone, DefenseZone defenseZone)
    {
        var hitChance = attackZone switch { AttackZone.Head => 70, AttackZone.Body => 90, _ => 85 };
        if (Random.Shared.Next(100) >= hitChance) return new(0, "MISS");
        if (Random.Shared.Next(100) < defender.CurrentCharacter!.DodgeChance) return new(0, "DODGED");
        var modifier = attackZone switch { AttackZone.Head => 1.35, AttackZone.Body => 1.0, _ => 0.85 };
        var attack = Damage(attacker);
        var critical = Random.Shared.Next(100) < attacker.CurrentCharacter!.CriticalChance;
        if (critical) modifier *= 1.75;
        var damage = Math.Max(1, (int)Math.Round(attack * modifier) - Defense(defender) / 2);
        var blocked = (int)attackZone == (int)defenseZone;
        if (blocked) damage = Math.Max(1, damage / 4);
        return new(damage, $"{damage} damage" + (blocked ? " · BLOCKED" : "") + (critical ? " · CRITICAL" : ""));
    }

    private BattleResult Finish(BattleSession s, Player winner, Player loser, string log)
    {
        winner.RefreshDailyCounters(); winner.ArenaWins++; winner.DailyWins++;
        winner.Gold += winner.IsVip ? 375 : 250; winner.AddExperience(winner.IsVip ? 300 : 200);
        loser.ArenaLosses++; loser.AddExperience(50);
        winner.ArenaRank = Rank(winner.ArenaWins); loser.ArenaRank = Rank(loser.ArenaWins); s.Record.Status=BattleStatus.Completed; s.Record.WinnerPlayerId=winner.Id; s.Record.FinishedAtUtc=DateTime.UtcNow;
        Remove(s);
        return Result(true, true, true, Status(s, log) + Environment.NewLine + Environment.NewLine + $"🏆 {winner.Username} WINS!" + Environment.NewLine + $"Reward: {(winner.IsVip ? 375 : 250)} Gold + {(winner.IsVip ? 300 : 200)} XP", s.First, s.Second, s.Record);
    }

    private BattleResult FinishDraw(BattleSession s, string log)
    {
        s.First.AddExperience(100); s.Second.AddExperience(100); s.Record.Status=BattleStatus.Completed; s.Record.FinishedAtUtc=DateTime.UtcNow; Remove(s);
        return Result(true, true, true, Status(s, log) + Environment.NewLine + Environment.NewLine + "🤝 DRAW! Both players receive 100 XP.", s.First, s.Second, s.Record);
    }

    private void Remove(BattleSession s) { _sessions.TryRemove(s.First.TelegramId, out _); _sessions.TryRemove(s.Second.TelegramId, out _); }
    private bool TrySession(long id, out BattleSession session, out BattleResult? error)
    { if (_sessions.TryGetValue(id, out var found)) { session = found; error = null; return true; } session = null!; error = new(false, true, false, "No active battle.", id, id); return false; }
    private static BattleResult Private(BattleSession s, long id, bool ok, string text) => new(ok, false, false, text, id, id, s.Record);
    private static BattleResult Result(bool ok, bool done, bool broadcast, string text, Player one, Player two, BattleRecord? record = null) => new(ok, done, broadcast, text, one.TelegramId, two.TelegramId, record);
    private static Player Player(BattleSession s, long id) => s.First.TelegramId == id ? s.First : s.Second;
    private static RoundChoice Choice(BattleSession s, long id) => s.First.TelegramId == id ? s.FirstChoice : s.SecondChoice;
    private static int Health(BattleSession s, long id) => s.First.TelegramId == id ? s.FirstHealth : s.SecondHealth;
    private static void SetHealth(BattleSession s, long id, int hp) { if (s.First.TelegramId == id) s.FirstHealth = hp; else s.SecondHealth = hp; }
    private static int MaxHealth(Player p) => p.CurrentCharacter!.Health + p.InventoryItems.Where(x => x.IsEquipped).Sum(x => x.Item.HealthBonus);
    private static int Damage(Player p) => p.CurrentCharacter!.Damage + p.InventoryItems.Where(x => x.IsEquipped).Sum(x => x.Item.AttackBonus) + (p.ActivePet is null ? 0 : 2);
    private static int Defense(Player p) => p.CurrentCharacter!.Defense + p.InventoryItems.Where(x => x.IsEquipped).Sum(x => x.Item.DefenseBonus);
    private static string Rank(int wins) => wins switch { >= 100 => "Diamond", >= 50 => "Platinum", >= 25 => "Gold", >= 10 => "Silver", _ => "Bronze" };
    private static string Status(BattleSession s, string text) => $"{text}{Environment.NewLine}{Environment.NewLine}{s.First.Username}: ❤️ {Math.Max(0, s.FirstHealth)}/{MaxHealth(s.First)}{Environment.NewLine}{s.Second.Username}: ❤️ {Math.Max(0, s.SecondHealth)}/{MaxHealth(s.Second)}";

    private sealed record DamageResult(int Damage, string Text);
    private sealed class RoundChoice { public AttackZone? Attack { get; set; } public DefenseZone? Defense { get; set; } public bool Submitted { get; set; } public bool UsedPotion { get; set; } }
    private sealed class BattleSession
    {
        public BattleSession(Player first, Player second, int firstHp, int secondHp) { First = first; Second = second; FirstHealth = firstHp; SecondHealth = secondHp; Record = new BattleRecord { PlayerOneId=first.Id, PlayerTwoId=second.Id, Status=BattleStatus.Active, StartedAtUtc=DateTime.UtcNow }; }
        public object Sync { get; } = new(); public Player First { get; } public Player Second { get; } public BattleRecord Record { get; }
        public int FirstHealth { get; set; } public int SecondHealth { get; set; } public int Round { get; set; } = 1;
        public RoundChoice FirstChoice { get; set; } = new(); public RoundChoice SecondChoice { get; set; } = new();
    }
}
