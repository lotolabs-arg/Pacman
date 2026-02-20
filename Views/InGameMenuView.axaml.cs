using Avalonia.Controls;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the in-game overlay menu.
/// Displays current score, remaining lives, and context states like paused or game over.
/// </summary>
public partial class InGameMenuView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InGameMenuView"/> class.
    /// </summary>
    public InGameMenuView()
    {
        InitializeComponent();
    }
}