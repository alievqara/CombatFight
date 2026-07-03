using CombatFight.Application.Features.Admin;
using CombatFight.Application.Features.Arena;
using CombatFight.Application.Features.Chat;
using CombatFight.Application.Features.Clans;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Features.Fight;
using CombatFight.Application.Features.Friends;
using CombatFight.Application.Features.Players;
using CombatFight.Application.Services;
using CombatFight.Domain.Enums;
using CombatFight.Infrastructure.Localization;
using CombatFight.Infrastructure.Telegram.Handlers;
using CombatFight.Infrastructure.Telegram.Keyboards;
using CombatFight.Infrastructure.Telegram.Services;
using CombatFight.Persistence;
using CombatFight.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var token = builder.Configuration["Telegram:BotToken"];
if (string.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Telegram:BotToken is missing. Set Telegram__BotToken.");
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connection)) throw new InvalidOperationException("DefaultConnection is missing. Set ConnectionStrings__DefaultConnection.");

builder.Services.AddPooledDbContextFactory<CombatFightDbContext>(options => options.UseNpgsql(connection));
builder.Services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(token));
builder.Services.AddSingleton<ILocalizationService, JsonLocalizationService>();
builder.Services.AddSingleton<PlayerRepository>();
builder.Services.AddSingleton<IPlayerService, PlayerService>();
builder.Services.AddSingleton<IFriendshipStore, EfFriendshipStore>();
builder.Services.AddSingleton<FriendshipService>();
builder.Services.AddSingleton<AdminService>();
builder.Services.AddSingleton<AccountCreationService>();
builder.Services.AddSingleton<PresenceService>();
builder.Services.AddSingleton<DuelInvitationService>();
builder.Services.AddSingleton<IBattleHistoryStore, EfBattleHistoryStore>();
builder.Services.AddSingleton<BattleService>();
builder.Services.AddSingleton<IChatMessageStore, EfChatMessageStore>();
builder.Services.AddSingleton<GlobalChatService>();
builder.Services.AddSingleton<IClanStore, EfClanStore>();
builder.Services.AddSingleton<ClanService>();
builder.Services.AddSingleton<ShopService>();
builder.Services.AddSingleton<RewardService>();
builder.Services.AddSingleton<IEconomyStore, EfEconomyStore>();
builder.Services.AddSingleton<GiftService>();

builder.Services.AddSingleton<AdminHandler>();
builder.Services.AddSingleton<AccountCreationHandler>();
builder.Services.AddSingleton<BattleHandler>();
builder.Services.AddSingleton<ProfileHandler>();
builder.Services.AddSingleton<InventoryHandler>();
builder.Services.AddSingleton<EquipmentHandler>();
builder.Services.AddSingleton<ArenaHandler>();
builder.Services.AddSingleton<GlobalChatHandler>();
builder.Services.AddSingleton<ClanHandler>();
builder.Services.AddSingleton<FriendsHandler>();
builder.Services.AddSingleton<GameMenuHandler>();
builder.Services.AddSingleton<GiftHandler>();
builder.Services.AddSingleton<UpdateRouter>();
builder.Services.AddHostedService<TelegramBotHostedService>();

var app = builder.Build();
var localization = app.Services.GetRequiredService<ILocalizationService>();
MainMenuKeyboard.Configure(localization);
MenuText.Configure(localization);

if (builder.Configuration.GetValue<bool>("Database:AutoMigrate"))
{
    await using var db = await app.Services.GetRequiredService<IDbContextFactory<CombatFightDbContext>>().CreateDbContextAsync();
    await db.Database.MigrateAsync();
}

try
{
    await using var db = await app.Services.GetRequiredService<IDbContextFactory<CombatFightDbContext>>().CreateDbContextAsync();
    await db.Battles.Where(x => x.Status == BattleStatus.Active)
        .ExecuteUpdateAsync(x => x.SetProperty(b => b.Status, BattleStatus.Expired).SetProperty(b => b.FinishedAtUtc, DateTime.UtcNow));
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Could not expire stale battles during startup.");
}

if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/health", async (IDbContextFactory<CombatFightDbContext> factory, CancellationToken ct) =>
{
    try { await using var db = await factory.CreateDbContextAsync(ct); return await db.Database.CanConnectAsync(ct) ? Results.Ok(new { status="healthy", database="connected" }) : Results.Json(new { status="degraded", database="unavailable" },statusCode:503); }
    catch { return Results.Json(new { status="unhealthy", database="error" },statusCode:503); }
});
app.MapGet("/version", () => Results.Ok(new { name="CombatFight", version="2.0.0", framework=".NET 9" }));
app.Run();