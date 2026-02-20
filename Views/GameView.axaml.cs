using Avalonia.Controls;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the main gameplay view.
/// Acts as a container aligning the game board and the in-game menu overlay side-by-side.
/// </summary>
public partial class GameView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GameView"/> class.
    /// </summary>
    public GameView()
    {
        InitializeComponent();
    }
}