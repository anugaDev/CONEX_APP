using System.Globalization;
using CONEX_APP.Localization.Languages;

namespace CONEX_APP.Localization;

public static class TextBuilder
{
    public const Language DefaultLanguage = Language.Spanish;

    private static readonly IReadOnlyDictionary<Language, LanguagePack> Packs =
        new LanguagePack[]
        {
            new SpanishLanguagePack(),
        }.ToDictionary(pack => pack.Language);

    private static LanguagePack _current = Packs[DefaultLanguage];

    public static Language CurrentLanguage => _current.Language;

    public static CultureInfo Culture => _current.Culture;

    public static IEnumerable<Language> AvailableLanguages => Packs.Keys;

    public static void SetLanguage(Language language)
    {
        if (!Packs.TryGetValue(language, out LanguagePack? pack))
            throw new ArgumentException($"Language '{language}' has no registered LanguagePack.", nameof(language));

        _current = pack;
    }

    public static string Get(TextCode code)
    {
        if (_current.TryGet(code, out string text))
            return text;

        if (Packs[DefaultLanguage].TryGet(code, out string fallback))
            return fallback;

        return $"[{code}]";
    }

    public static string Get(TextCode code, params object?[] args) =>
        string.Format(Culture, Get(code), args);

    public static string DayName(DayOfWeek day) => Get(day switch
    {
        DayOfWeek.Monday => TextCode.Day_Monday,
        DayOfWeek.Tuesday => TextCode.Day_Tuesday,
        DayOfWeek.Wednesday => TextCode.Day_Wednesday,
        DayOfWeek.Thursday => TextCode.Day_Thursday,
        DayOfWeek.Friday => TextCode.Day_Friday,
        DayOfWeek.Saturday => TextCode.Day_Saturday,
        _ => TextCode.Day_Sunday
    });

    public static IReadOnlyDictionary<Language, IReadOnlyList<TextCode>> GetMissingCodes() =>
        Packs.Values
            .Select(pack => (pack.Language, Missing: pack.GetMissingCodes()))
            .Where(entry => entry.Missing.Count > 0)
            .ToDictionary(entry => entry.Language, entry => entry.Missing);
}
