using Telegram.Bot.Types.ReplyMarkups;
namespace CombatFight.Infrastructure.Telegram.Keyboards;
public static class LanguageKeyboard
{
    public static readonly IReadOnlyDictionary<string,string> Labels = new Dictionary<string,string>
    {
        ["🇬🇧 English"]="en", ["🇦🇿 Azərbaycanca"]="az", ["🇹🇷 Türkçe"]="tr", ["🇷🇺 Русский"]="ru", ["🇺🇦 Українська"]="uk",
        ["🇹🇯 Тоҷикӣ"]="tg", ["🇰🇬 Кыргызча"]="ky", ["🇰🇿 Қазақша"]="kk", ["🇺🇿 O‘zbekcha"]="uz", ["🇬🇪 ქართული"]="ka"
    };
    public static ReplyKeyboardMarkup Get() => new(Labels.Keys.Chunk(2).Select(row => row.Select(x => new KeyboardButton(x)).ToArray()).ToArray()) { ResizeKeyboard=true, IsPersistent=true };
    public static bool TryGetCode(string text, out string code) => Labels.TryGetValue(text, out code!);
}