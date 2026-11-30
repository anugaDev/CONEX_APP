using System;
using System.Windows.Input;
using CONEX_APP.Presentation.Commands;

namespace CONEX_APP.Presentation.ViewModels;

public class HomeViewModel : ViewModelBase
{
    public ICommand GoToUsersCommand { get; }
    public ICommand GoToClassesCommand { get; }
    public ICommand GoToReportsCommand { get; }
    public ICommand ExitCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand GoToInstructionsCommand { get; }

    public HomeViewModel(Action navigateToUsers, Action navigateToClasses, Action navigateToReports, Action exitAction, Action openSettings,
        Action navigateToInstructions)
    {
        GoToInstructionsCommand = new RelayCommand(_ => navigateToInstructions());
        GoToUsersCommand = new RelayCommand(_ => navigateToUsers());
        GoToClassesCommand = new RelayCommand(_ => navigateToClasses());
        GoToReportsCommand = new RelayCommand(_ => navigateToReports());
        ExitCommand = new RelayCommand(_ => exitAction());
        OpenSettingsCommand = new RelayCommand(_ => openSettings());
    }
}
