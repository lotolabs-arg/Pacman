using Avalonia.Controls;

namespace Pacman.Views;

/// <summary>
/// Code-behind for the visual grid rendering view.
/// Houses the ItemsControl that binds to and displays all game elements (walls, pellets, entities).
/// </summary>
public partial class BoardView : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BoardView"/> class.
    /// </summary>
    public BoardView()
    {
        InitializeComponent();
    }
}