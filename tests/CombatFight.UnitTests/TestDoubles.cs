using CombatFight.Application.Features.Clans;
using CombatFight.Application.Features.Economy;
using CombatFight.Application.Features.Friends;
using CombatFight.Application.Services;
using CombatFight.Domain.Entities;
using CombatFight.Domain.Enums;
using CombatFight.Domain.Factories;
namespace CombatFight.UnitTests;
internal sealed class InMemoryPlayerService:IPlayerService{
 readonly List<Player> items=[];
 public Task<Player?> GetByTelegramIdAsync(long id,CancellationToken ct=default)=>Task.FromResult(items.FirstOrDefault(x=>x.TelegramId==id));
 public Task<Player?> GetByNicknameAsync(string name,CancellationToken ct=default)=>Task.FromResult(items.FirstOrDefault(x=>x.NormalizedUsername==Player.NormalizeUsername(name)));
 public Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<Player>>(items.ToArray());
 public Task<bool> UsernameExistsAsync(string name,CancellationToken ct=default)=>Task.FromResult(items.Any(x=>x.NormalizedUsername==Player.NormalizeUsername(name)));
 public Task<Player> CreateAsync(long id,string name,CharacterType avatar,string languageCode="en",CancellationToken ct=default){if(items.Any(x=>x.TelegramId==id||x.NormalizedUsername==Player.NormalizeUsername(name)))throw new InvalidOperationException();var p=StarterAccountFactory.Create(id,name,avatar,languageCode);items.Add(p);return Task.FromResult(p);}
 public Task SaveAsync(Player p,CancellationToken ct=default)=>Task.CompletedTask;
 public Task TouchActiveAsync(long id,CancellationToken ct=default){var p=items.FirstOrDefault(x=>x.TelegramId==id);if(p is not null)p.LastActiveAtUtc=DateTime.UtcNow;return Task.CompletedTask;}
 public Task<int> CountAsync(CancellationToken ct=default)=>Task.FromResult(items.Count);
 public Task<int> CountActiveSinceAsync(DateTime since,CancellationToken ct=default)=>Task.FromResult(items.Count(x=>x.LastActiveAtUtc>=since));}
internal sealed class FakeLocalizationService:ILocalizationService{
 static readonly string[] languages=["en","az","tr","ru","uk","tg","ky","kk","uz","ka"];
 public IReadOnlyCollection<string> SupportedLanguages=>languages;
 public string NormalizeLanguage(string? code)=>languages.Contains(code?.ToLowerInvariant())?code!.ToLowerInvariant():"en";
 public string Get(string? language,string key,params object[] args)=>args.Length==0?key:string.Format(key,args);}
internal sealed class InMemoryEconomyStore:IEconomyStore{
 public Task<bool> TransferGoldAsync(Guid sender,Guid receiver,int amount,CancellationToken ct=default)=>Task.FromResult(amount>0);
 public Task ApplyAsync(Guid id,EconomyTransactionType type,int gold,int gems,string description,Guid? relatedPlayerId=null,Guid? relatedItemId=null,CancellationToken ct=default)=>Task.CompletedTask;}
internal sealed class InMemoryClanStore:IClanStore{
 readonly List<Clan> clans=[];
 public Task<bool> NameExistsAsync(string n,CancellationToken ct=default)=>Task.FromResult(clans.Any(x=>x.NormalizedName==n));
 public Task<ClanResult> CreateAsync(Player p,string name,string normalized,CancellationToken ct=default){var c=new Clan{Name=name,NormalizedName=normalized,OwnerPlayerId=p.Id,OwnerTelegramId=p.TelegramId,MemberIds=[p.TelegramId]};clans.Add(c);p.ClanName=name;return Task.FromResult(new ClanResult(true,"Created",c));}
 public Task<ClanResult> JoinAsync(Player p,string normalized,CancellationToken ct=default){var c=clans.FirstOrDefault(x=>x.NormalizedName==normalized);if(c is null)return Task.FromResult(new ClanResult(false,"Not found"));c.MemberIds.Add(p.TelegramId);p.ClanName=c.Name;return Task.FromResult(new ClanResult(true,"Joined",c));}
 public Task<ClanResult> LeaveAsync(Player p,CancellationToken ct=default){var c=clans.FirstOrDefault(x=>x.MemberIds.Contains(p.TelegramId));if(c is null)return Task.FromResult(new ClanResult(false,"Not found"));c.MemberIds.Remove(p.TelegramId);p.ClanName=null;return Task.FromResult(new ClanResult(true,"Left",c));}
 public Task<Clan?> GetForAsync(Player p,CancellationToken ct=default)=>Task.FromResult(clans.FirstOrDefault(x=>x.MemberIds.Contains(p.TelegramId)));
 public Task<IReadOnlyCollection<Clan>> GetRankingsAsync(CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<Clan>>(clans.ToArray());
 public Task<int> CountAsync(CancellationToken ct=default)=>Task.FromResult(clans.Count);}
internal sealed class InMemoryFriendshipStore:IFriendshipStore{
 readonly List<FriendRequest> requests=[];readonly HashSet<(Guid,Guid)> friends=[];readonly HashSet<(Guid,Guid)> blocks=[];
 static (Guid,Guid) Pair(Guid a,Guid b)=>a.CompareTo(b)<0?(a,b):(b,a);
 public Task<bool> IsBlockedEitherAsync(Guid a,Guid b,CancellationToken ct=default)=>Task.FromResult(blocks.Contains((a,b))||blocks.Contains((b,a)));
 public Task<bool> AreFriendsAsync(Guid a,Guid b,CancellationToken ct=default)=>Task.FromResult(friends.Contains(Pair(a,b)));
 public Task<FriendRequest?> FindPendingAsync(Guid a,Guid b,CancellationToken ct=default)=>Task.FromResult(requests.FirstOrDefault(x=>x.Status==FriendRequestStatus.Pending&&((x.SenderPlayerId==a&&x.ReceiverPlayerId==b)||(x.SenderPlayerId==b&&x.ReceiverPlayerId==a))));
 public Task AddRequestAsync(FriendRequest r,CancellationToken ct=default){requests.Add(r);return Task.CompletedTask;}
 public Task<FriendRequest?> GetRequestAsync(Guid id,CancellationToken ct=default)=>Task.FromResult(requests.FirstOrDefault(x=>x.Id==id));
 public Task AcceptAsync(FriendRequest r,CancellationToken ct=default){r.Status=FriendRequestStatus.Accepted;friends.Add(Pair(r.SenderPlayerId,r.ReceiverPlayerId));return Task.CompletedTask;}
 public Task SetRequestStatusAsync(Guid id,FriendRequestStatus status,CancellationToken ct=default){requests.First(x=>x.Id==id).Status=status;return Task.CompletedTask;}
 public Task RemoveFriendshipAsync(Guid a,Guid b,CancellationToken ct=default){friends.Remove(Pair(a,b));return Task.CompletedTask;}
 public Task BlockAsync(Guid a,Guid b,CancellationToken ct=default){blocks.Add((a,b));friends.Remove(Pair(a,b));return Task.CompletedTask;}
 public Task UnblockAsync(Guid a,Guid b,CancellationToken ct=default){blocks.Remove((a,b));return Task.CompletedTask;}
 public Task<IReadOnlyCollection<Guid>> GetFriendIdsAsync(Guid id,CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<Guid>>(friends.Where(x=>x.Item1==id||x.Item2==id).Select(x=>x.Item1==id?x.Item2:x.Item1).ToArray());
 public Task<IReadOnlyCollection<FriendRequest>> GetIncomingAsync(Guid id,CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<FriendRequest>>(requests.Where(x=>x.ReceiverPlayerId==id&&x.Status==FriendRequestStatus.Pending).ToArray());
 public Task<IReadOnlyCollection<FriendRequest>> GetSentAsync(Guid id,CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<FriendRequest>>(requests.Where(x=>x.SenderPlayerId==id&&x.Status==FriendRequestStatus.Pending).ToArray());
 public Task<IReadOnlyCollection<Guid>> GetBlockedIdsAsync(Guid id,CancellationToken ct=default)=>Task.FromResult<IReadOnlyCollection<Guid>>(blocks.Where(x=>x.Item1==id).Select(x=>x.Item2).ToArray());}
