using System.Windows.Input;
using CONEX_APP.Localization;
using CONEX_APP.Presentation.Commands;
using CONEX_APP.Presentation.Models;

namespace CONEX_APP.Presentation.ViewModels.Instructions;

public class InstructionsViewModel : ViewModelBase
{
    private static readonly (TextCode Title, TextCode Body)[] SectionCodes =
    {
        (TextCode.Instructions_Navigation_Title, TextCode.Instructions_Navigation_Body),
        (TextCode.Instructions_Users_Title, TextCode.Instructions_Users_Body),
        (TextCode.Instructions_Renewals_Title, TextCode.Instructions_Renewals_Body),
        (TextCode.Instructions_Classes_Title, TextCode.Instructions_Classes_Body),
        (TextCode.Instructions_Waitlist_Title, TextCode.Instructions_Waitlist_Body),
        (TextCode.Instructions_Documents_Title, TextCode.Instructions_Documents_Body),
        (TextCode.Instructions_Reports_Title, TextCode.Instructions_Reports_Body),
        (TextCode.Instructions_Settings_Title, TextCode.Instructions_Settings_Body),
        (TextCode.Instructions_Data_Title, TextCode.Instructions_Data_Body),
    };

    public ICommand GoBackCommand { get; }

    public IReadOnlyList<InstructionSection> Sections { get; } = SectionCodes
        .Select(codes => new InstructionSection(TextBuilder.Get(codes.Title), TextBuilder.Get(codes.Body)))
        .ToList();

    public InstructionsViewModel(Action goBack)
    {
        GoBackCommand = new RelayCommand(_ => goBack());
    }
}
