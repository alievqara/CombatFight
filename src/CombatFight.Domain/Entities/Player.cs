namespace CombatFight.Domain.Entities;

public sealed class Player
{
    public Guid Id { get; set; }
    public long TelegramId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
    public int Gold { get; set; } = 500;
    public int Gems { get; set; }
    public string ArenaRank { get; set; } = "Bronze";
    public int ArenaWins { get; set; }
    public int ArenaLosses { get; set; }
    public int DailyWins { get; set; }
    public DateTime DailyWinsDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? LastDailyRewardUtc { get; set; }
    public DateTime? LastQuestClaimUtc { get; set; }
    public string? ClanName { get; set; }
    public string LanguageCode { get; set; } = "en";
    public bool IsVip { get; set; }
    public bool AllowDuelInvites { get; set; } = true;
    public bool ChatNotifications { get; set; } = true;
    public string? ActivePet { get; set; }
    public string? ActiveMount { get; set; }
    public Guid CurrentCharacterId { get; set; }
    public List<Character> Characters { get; set; } = [];
    public List<InventoryItem> InventoryItems { get; set; } = [];

    public Character? CurrentCharacter => Characters.FirstOrDefault(x => x.Id == CurrentCharacterId);
    public int ExperienceToNextLevel => Level * 1000;

    public int Power
    {
        get
        {
            var character = CurrentCharacter;
            if (character is null) return 0;
            var equipped = InventoryItems.Where(x => x.IsEquipped).ToArray();
            var petBonus = ActivePet is null ? 0 : 10;
            var mountBonus = ActiveMount is null ? 0 : 10;
            return character.Health + character.Damage * 4 + character.Defense * 3 + character.Speed * 2
                + equipped.Sum(x => x.Item.AttackBonus * 4 + x.Item.DefenseBonus * 3 + x.Item.HealthBonus)
                + petBonus + mountBonus;
        }
    }

    public void AddExperience(int amount)
    {
        Experience += Math.Max(0, amount);
        while (Experience >= ExperienceToNextLevel)
        {
            Experience -= ExperienceToNextLevel;
            Level++;
            if (CurrentCharacter is not null) CurrentCharacter.Level++;
        }
    }

    public void RefreshDailyCounters()
    {
        if (DailyWinsDateUtc != DateTime.UtcNow.Date)
        {
            DailyWinsDateUtc = DateTime.UtcNow.Date;
            DailyWins = 0;
        }
    }
}
