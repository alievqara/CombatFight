# CombatFight Telegram RPG MVP

## Oynanabilir özellikler

- Nickname ve 5 avatar ile hesap oluşturma
- Online Arena lobby: 10 oyunculuk sayfalar, yenileme ve nickname arama
- Accept/Decline düello davetleri ve 2 dakikalık davet süresi
- Hedef bölgeli savaş: Head, Body, Legs saldırı ve savunması
- İki taraf seçimini tamamladıktan sonra eşzamanlı raund çözümü
- Hit chance, block, dodge, crit, potion, HP ve combat log
- Arena Gold/XP ödülleri, win/loss ve rank
- Yalnızca odaya katılanların gördüğü Global Chat ve spam limiti
- Clan oluşturma, katılma, ayrılma ve clan rankings
- Nickname ile Gold hediyesi ve alıcı bildirimi
- Inventory, ekipman takma/çıkarma, Shop, Pets, Mounts
- Daily Reward, Daily Quest, Rankings ve VIP preview
- English, Azərbaycanca ve Türkçe menü
- Duel privacy ve chat notification ayarları

## Çalıştırma

```powershell
$env:Telegram__BotToken = "token"
dotnet run --project src/CombatFight.API
```

İki Telegram hesabında /start ile hesap oluştur. Her iki hesap son 10 dakika içinde aktifse Arena listesinde görünür. Bir oyuncuyu seç veya nickname ile ara, daveti kabul et ve savaşta bir saldırı ile bir savunma bölgesi seçtikten sonra Submit Round düğmesine bas.

## Test

```powershell
dotnet test CombatFight.slnx
```

Bu sürüm tek çalışan bot instance'ında tam oynanabilir MVP'dir. Veriler RAM'dedir; uygulama yeniden başlatılırsa sıfırlanır. Production sonraki adımı PostgreSQL/EF Core ve Telegram Stars ödeme doğrulamasıdır.
