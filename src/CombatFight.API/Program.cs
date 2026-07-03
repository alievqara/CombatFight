using CombatFight.Application.Features.Arena;
using CombatFight.Application.Features.Chat;
using CombatFight.Application.Features.Clans;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Features.Fight;
using CombatFight.Application.Features.Players;
using CombatFight.Application.Services;
using CombatFight.Infrastructure.Telegram.Handlers;
using CombatFight.Infrastructure.Telegram.Services;
using CombatFight.Persistence.Repositories;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var token = builder.Configuration["Telegram:BotToken"];
if (string.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Telegram:BotToken is missing in configuration");
builder.Services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(token));

builder.Services.AddSingleton<PlayerRepository>();
builder.Services.AddSingleton<IPlayerService, PlayerService>();
builder.Services.AddSingleton<AccountCreationService>();
builder.Services.AddSingleton<PresenceService>();
builder.Services.AddSingleton<DuelInvitationService>();
builder.Services.AddSingleton<BattleService>();
builder.Services.AddSingleton<GlobalChatService>();
builder.Services.AddSingleton<ClanService>();
builder.Services.AddSingleton<ShopService>();
builder.Services.AddSingleton<RewardService>();
builder.Services.AddSingleton<GiftService>();

builder.Services.AddSingleton<AccountCreationHandler>();
builder.Services.AddSingleton<BattleHandler>();
builder.Services.AddSingleton<ProfileHandler>();
builder.Services.AddSingleton<InventoryHandler>();
builder.Services.AddSingleton<EquipmentHandler>();
builder.Services.AddSingleton<ArenaHandler>();
builder.Services.AddSingleton<GlobalChatHandler>();
builder.Services.AddSingleton<ClanHandler>();
builder.Services.AddSingleton<GameMenuHandler>();
builder.Services.AddSingleton<GiftHandler>();
builder.Services.AddSingleton<UpdateRouter>();
builder.Services.AddHostedService<TelegramBotHostedService>();

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
