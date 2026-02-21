using Avalonia.Controls;
using Avalonia.Input;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Represents the end-of-game overlay screen (Game Over or Victory).
/// The initials text box does NOT receive focus automatically — the player must click it
/// explicitly, allowing them to skip saving by pressing Enter/Space without typing anything.
/// </summary>
public partial class GameOverView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GameOverView"/> class.
    /// </summary>
    public GameOverView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Intercepts key presses on the text box. If Enter or Space is pressed,
    /// it prevents the default behavior and forwards the command to the ViewModel.
    /// </summary>
    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not GameOverViewModel viewModel)
        {
            return;
        }
        if (e.Key != Key.Enter && e.Key != Key.Space)
        {
            return;
        }
        e.Handled = true;
        viewModel.HandleInput(e.Key.ToString().ToUpper());
    }
}