using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public GameViewModel GameViewModel { get; } = new GameViewModel();
    
}