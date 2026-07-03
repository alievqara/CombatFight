# CombatFight V2.0

CombatFight is a multiplayer Telegram RPG built with ASP.NET Core and .NET 9. V2 keeps live duel turns and room membership in memory while moving accounts, characters, inventory, clans, friendships, chat history, economy transactions, and battle history to PostgreSQL.

## Architecture

- `CombatFight.Domain`: entities, enums, starter catalog, domain behavior
- `CombatFight.Application`: feature services and persistence/localization abstractions
- `CombatFight.Persistence`: EF Core PostgreSQL context, focused stores, migrations
- `CombatFight.Infrastructure`: Telegram polling, handlers, keyboards, JSON localization
- `CombatFight.API`: composition root, health/version endpoints, startup policy
- `CombatFight.GameEngine`, `Contracts`, `Shared`: supporting projects
- `CombatFight.UnitTests`: application/domain tests without Telegram token or PostgreSQL

Supported languages: English (`en`), Azerbaijani (`az`), Turkish (`tr`), Russian (`ru`), Ukrainian (`uk`), Tajik (`tg`), Kyrgyz (`ky`), Kazakh (`kk`), Uzbek (`uz`), and Georgian (`ka`). Missing translations fall back to English; unknown keys are shown as `[missing:key]`.

## Requirements

- .NET SDK 9
- PostgreSQL 15 or newer
- A Telegram bot token from BotFather

## Configuration

Secrets must be supplied as environment variables and must not be committed.

| Variable | Required | Example/meaning |
|---|---:|---|
| `Telegram__BotToken` | Yes | Telegram bot token |
| `ConnectionStrings__DefaultConnection` | Yes | Npgsql connection string |
| `ASPNETCORE_ENVIRONMENT` | No | `Development` or `Production` |
| `ASPNETCORE_URLS` | No | e.g. `http://127.0.0.1:5080` |
| `Database__AutoMigrate` | No | `true` only when explicitly desired; default `false` |
| `Admin__TelegramIds` | No | comma-separated Telegram user IDs |

Copy `.env.example` only as a reference. The app reads process environment variables; it does not load `.env` automatically.

## PostgreSQL setup

Create a role/database using your own strong password:

```sql
CREATE ROLE combatfight WITH LOGIN PASSWORD '<strong-password>';
CREATE DATABASE combatfight OWNER combatfight;
```

PowerShell local setup:

```powershell
$env:Telegram__BotToken = '<telegram-token>'
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=combatfight;Username=combatfight;Password=<strong-password>'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet restore CombatFight.slnx
dotnet ef database update --project src/CombatFight.Persistence --startup-project src/CombatFight.API
dotnet run --project src/CombatFight.API
```

Linux/macOS uses the same variable names with `export`.

Create a later migration with:

```powershell
dotnet ef migrations add <MigrationName> --project src/CombatFight.Persistence --startup-project src/CombatFight.API --output-dir Migrations
dotnet ef database update --project src/CombatFight.Persistence --startup-project src/CombatFight.API
```

Production does not migrate automatically. Prefer applying migrations as a deployment step. `Database__AutoMigrate=true` is an explicit opt-in for small controlled deployments.

## Bot flow

New users choose language, unique nickname, and fighter avatar. Existing users are loaded by Telegram ID. The main menu exposes profile, inventory/equipment, arena, friends, clans, shop/rewards, settings, language, and room-scoped global chat.

Arena lists online players 10 per page and supports exact nickname invitations. Battles use attack/defense zones and persist their start, rounds, result, and rewards. Active database battle rows left by a restart are marked expired during startup; live round choices themselves are intentionally not restored.

Friends support requests, accept/decline, removal, block/unblock, online state, and direct online-friend duel invitations. Blocking removes the friendship, cancels pending requests, and prevents new friend requests.

Admin commands are available only to IDs in `Admin__TelegramIds`:

- `/admin stats`
- `/admin grant <nickname> <gold>,<gems>`
- `/admin broadcast <message>`

## Health and operations

- `GET /health`: app/database connectivity without secret details
- `GET /version`: public build identity
- Swagger is enabled only in Development.

Run tests:

```powershell
dotnet test CombatFight.slnx
```

Publish for Linux:

```bash
dotnet publish src/CombatFight.API/CombatFight.API.csproj -c Release -o /opt/combatfight/app
sudo cp deploy/combatfight.service.example /etc/systemd/system/combatfight.service
sudo systemctl daemon-reload
sudo systemctl enable --now combatfight
```

Store real variables in a root-readable environment file such as `/etc/combatfight/combatfight.env`, never in the unit file or repository.

## Current limitations

- Active duel choices, registration-in-progress, presence, pending invitation timers, and global-chat room membership are process-local. Persistent completed game data survives restarts.
- JSON has English fallback for incomplete translated keys; translation review by native speakers is recommended before a commercial launch.
- Telegram polling is intended for one bot process. Multi-instance deployment needs distributed locks/state or webhook routing.
- Payments/Telegram Stars are not enabled; premium remains game-preview behavior.
