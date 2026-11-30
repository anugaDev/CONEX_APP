using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using CONEX_APP.Infrastructure.Data;
using CONEX_APP.Presentation.Views;
using CONEX_APP.Localization;

namespace CONEX_APP;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        ApplyLanguageCulture();
#if DEBUG
        WarnAboutMissingTexts();
#endif

        base.OnStartup(e);

        // Production = BD con los datos reales. Test = BD vacía para desarrollo.
        DatabasePaths.Mode = DatabaseMode.Production;

        DatabaseStartupResult database;
        try
        {
            database = DatabaseBootstrapper.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                TextBuilder.Get(TextCode.App_DatabaseErrorMessage, ex.Message, DatabasePaths.CurrentDatabasePath),
                TextBuilder.Get(TextCode.App_DatabaseErrorTitle),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        if (database.MigratedFrom != null)
        {
            MessageBox.Show(
                TextBuilder.Get(TextCode.App_DatabaseMovedMessage, database.DatabasePath, database.MigratedFrom),
                TextBuilder.Get(TextCode.App_DatabaseMovedTitle),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        MainWindow window = new MainWindow();
        MainWindow = window;
        window.Show();
    }

    // Fechas, días de la semana y monedas según el idioma de la aplicación (TextBuilder), sea cual sea el de Windows.
    // WPF no usa la cultura del sistema en los Binding con StringFormat (por defecto usa en-US),
    // por eso además hay que cambiar la propiedad Language de todos los elementos.
    private static void ApplyLanguageCulture()
    {
        CultureInfo culture = TextBuilder.Culture;

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
    }

#if DEBUG
    // Aviso para desarrollo: algún TextCode no tiene texto en algún idioma.
    private static void WarnAboutMissingTexts()
    {
        IReadOnlyDictionary<Language, IReadOnlyList<TextCode>> missing = TextBuilder.GetMissingCodes();
        if (missing.Count == 0) return;

        string detail = string.Join("\n\n", missing.Select(entry =>
            $"{entry.Key}:\n{string.Join(", ", entry.Value)}"));
        MessageBox.Show($"Missing texts (TextCode without translation):\n\n{detail}", "Localization",
            MessageBoxButton.OK, MessageBoxImage.Warning);
    }
#endif
}
