using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents the base data model for any coordinate on the game board.
/// </summary>
public abstract partial class Cell : ObservableObject
{
    [ObservableProperty]
    private int _x;

    [ObservableProperty]
    private int _y;

    [ObservableProperty]
    private bool _isPacmanWalkable;
    
    [ObservableProperty]
    private bool _isGhostWalkable;

    protected Cell(int x, int y, bool isPacmanWalkable, bool isGhostWalkable)
    {
        this.X = x;
        this.Y = y;
        this.IsPacmanWalkable = isPacmanWalkable;
        this.IsGhostWalkable = isGhostWalkable;
    }
}
