using CombatFight.Application.Services;
using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class FriendsKeyboard
{
    public static ReplyKeyboardMarkup Get(string language, ILocalizationService localization) => new(new[]
    {
        new KeyboardButton[] { localization.Get(language,"friends.my"), localization.Get(language,"friends.add") },
        new KeyboardButton[] { localization.Get(language,"friends.incoming"), localization.Get(language,"friends.sent") },
        new KeyboardButton[] { localization.Get(language,"friends.remove"), localization.Get(language,"friends.block") },
        new KeyboardButton[] { localization.Get(language,"friends.blocked"), localization.Get(language,"friends.unblock") },
        new KeyboardButton[] { localization.Get(language,"friends.duel") },
        new KeyboardButton[] { localization.Get(language,"common.main_menu") }
    }) { ResizeKeyboard=true, IsPersistent=true };
}