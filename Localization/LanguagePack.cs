using System.Globalization;

namespace CONEX_APP.Localization;

public abstract class LanguagePack
{
    private IReadOnlyDictionary<TextCode, string>? _texts;

    public abstract Language Language { get; }

    public abstract CultureInfo Culture { get; }

    public IReadOnlyDictionary<TextCode, string> Texts => _texts ??= BuildTexts();

    protected abstract IReadOnlyDictionary<TextCode, string> BuildTexts();

    public bool TryGet(TextCode code, out string text)
    {
        if (Texts.TryGetValue(code, out string? value))
        {
            text = value;
            return true;
        }

        text = string.Empty;
        return false;
    }

    public IReadOnlyList<TextCode> GetMissingCodes() =>
        Enum.GetValues<TextCode>().Where(code => !Texts.ContainsKey(code)).ToList();
}
