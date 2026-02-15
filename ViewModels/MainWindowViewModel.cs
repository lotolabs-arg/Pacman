using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public string Greeting { get; } = "Welcome to Avalonia!";
}