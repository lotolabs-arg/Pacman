using Avalonia.Controls;
using Avalonia.Input;
using Pacman.ViewModels;

namespace Pacman.Views;

/// <summary>
/// Represents the Game Over overlay screen.
/// Captures player input for their pseudonym and blocks interaction with the game behind it.
/// </summary>
public partial class GameOverView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GameOverView"/> class.
    /// </summary>
    public GameOverView()
    {
        InitializeComponent();
        
        Loaded += (s, e) => InitialsTextBox.Focus();

        InitialsTextBox.Focus();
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