using CombatFight.Domain.Entities;
using CombatFight.Domain.Factories;
using Microsoft.EntityFrameworkCore;

namespace CombatFight.Persistence;

public sealed class CombatFightDbContext(DbContextOptions<CombatFightDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Clan> Clans => Set<Clan>();
    public DbSet<ClanMember> ClanMembers => Set<ClanMember>();
    public DbSet<FriendRequest> FriendRequests => Set<FriendRequest>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<BlockedPlayer> BlockedPlayers => Set<BlockedPlayer>();
    public DbSet<BattleRecord> Battles => Set<BattleRecord>();
    public DbSet<BattleRoundRecord> BattleRounds => Set<BattleRoundRecord>();
    public DbSet<GlobalChatMessage> GlobalChatMessages => Set<GlobalChatMessage>();
    public DbSet<EconomyTransaction> EconomyTransactions => Set<EconomyTransaction>();
    public DbSet<DailyQuestProgress> DailyQuestProgress => Set<DailyQuestProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var player = modelBuilder.Entity<Player>();
        player.ToTable("Players");
        player.HasKey(x => x.Id);
        player.HasIndex(x => x.TelegramId).IsUnique();
        player.HasIndex(x => x.NormalizedUsername).IsUnique();
        player.Property(x => x.Username).HasMaxLength(20);
        player.Property(x => x.NormalizedUsername).HasMaxLength(20);
        player.Property(x => x.DisplayName).HasMaxLength(64);
        player.Property(x => x.LanguageCode).HasMaxLength(5).HasDefaultValue("en");
        player.Property(x => x.Gold).HasDefaultValue(500);
        player.Property(x => x.ArenaRank).HasMaxLength(32);
        player.Ignore(x => x.CurrentCharacter);
        player.Ignore(x => x.ExperienceToNextLevel);
        player.Ignore(x => x.Power);
        player.HasMany(x => x.Characters).WithOne().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Cascade);
        player.HasMany(x => x.InventoryItems).WithOne().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Cascade);

        var character = modelBuilder.Entity<Character>();
        character.ToTable("Characters"); character.HasKey(x => x.Id); character.HasIndex(x => new { x.PlayerId, x.IsActive }); character.Ignore(x => x.Icon);

        var item = modelBuilder.Entity<Item>();
        item.ToTable("Items"); item.HasKey(x => x.Id); item.HasIndex(x => x.Code).IsUnique(); item.Property(x => x.Code).HasMaxLength(64); item.Property(x => x.NameKey).HasMaxLength(128); item.Property(x => x.DescriptionKey).HasMaxLength(128); item.HasData(StarterCatalog.Items());

        var inventory = modelBuilder.Entity<InventoryItem>();
        inventory.ToTable("InventoryItems"); inventory.HasKey(x => x.Id); inventory.HasIndex(x => new { x.PlayerId, x.ItemId }); inventory.HasOne(x => x.Item).WithMany().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);

        var clan = modelBuilder.Entity<Clan>();
        clan.ToTable("Clans"); clan.HasKey(x => x.Id); clan.HasIndex(x => x.NormalizedName).IsUnique(); clan.Property(x => x.Name).HasMaxLength(32); clan.Property(x => x.NormalizedName).HasMaxLength(32); clan.Ignore(x => x.OwnerTelegramId); clan.Ignore(x => x.MemberIds); clan.HasMany(x => x.Members).WithOne().HasForeignKey(x => x.ClanId).OnDelete(DeleteBehavior.Cascade);
        var member = modelBuilder.Entity<ClanMember>(); member.ToTable("ClanMembers"); member.HasKey(x => x.Id); member.HasIndex(x => new { x.ClanId, x.PlayerId }).IsUnique(); member.HasIndex(x => x.PlayerId);

        var request = modelBuilder.Entity<FriendRequest>(); request.ToTable("FriendRequests"); request.HasKey(x => x.Id); request.HasIndex(x => new { x.ReceiverPlayerId, x.Status }); request.HasIndex(x => new { x.SenderPlayerId, x.ReceiverPlayerId, x.Status });
        var friendship = modelBuilder.Entity<Friendship>(); friendship.ToTable("Friendships"); friendship.HasKey(x => x.Id); friendship.HasIndex(x => new { x.PlayerOneId, x.PlayerTwoId }).IsUnique(); friendship.HasIndex(x => x.PlayerTwoId);
        var blocked = modelBuilder.Entity<BlockedPlayer>(); blocked.ToTable("BlockedPlayers"); blocked.HasKey(x => x.Id); blocked.HasIndex(x => new { x.BlockerPlayerId, x.BlockedPlayerId }).IsUnique(); blocked.HasIndex(x => x.BlockedPlayerId);

        var battle = modelBuilder.Entity<BattleRecord>(); battle.ToTable("Battles"); battle.HasKey(x => x.Id); battle.HasIndex(x => new { x.PlayerOneId, x.Status }); battle.HasIndex(x => new { x.PlayerTwoId, x.Status }); battle.HasMany(x => x.Rounds).WithOne().HasForeignKey(x => x.BattleId).OnDelete(DeleteBehavior.Cascade);
        var round = modelBuilder.Entity<BattleRoundRecord>(); round.ToTable("BattleRounds"); round.HasKey(x => x.Id); round.HasIndex(x => new { x.BattleId, x.RoundNumber }).IsUnique();

        var chat = modelBuilder.Entity<GlobalChatMessage>(); chat.ToTable("GlobalChatMessages"); chat.HasKey(x => x.Id); chat.HasIndex(x => x.CreatedAtUtc); chat.Property(x => x.MessageText).HasMaxLength(1000);
        var tx = modelBuilder.Entity<EconomyTransaction>(); tx.ToTable("EconomyTransactions"); tx.HasKey(x => x.Id); tx.HasIndex(x => new { x.PlayerId, x.CreatedAtUtc }); tx.Property(x => x.Description).HasMaxLength(256);
        var quest = modelBuilder.Entity<DailyQuestProgress>(); quest.ToTable("DailyQuestProgress"); quest.HasKey(x => x.Id); quest.HasIndex(x => new { x.PlayerId, x.QuestCode, x.DateUtc }).IsUnique(); quest.Property(x => x.QuestCode).HasMaxLength(64);
    }
}