using System.Windows.Markup;

namespace CONEX_APP.Localization;

[MarkupExtensionReturnType(typeof(string))]
public class TextExtension : MarkupExtension
{
    public TextExtension()
    {
    }

    public TextExtension(TextCode code)
    {
        Code = code;
    }

    [ConstructorArgument("code")]
    public TextCode Code { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider) => TextBuilder.Get(Code);
}
