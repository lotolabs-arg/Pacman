using CommunityToolkit.Mvvm.ComponentModel;

namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents the foundational building block of the game grid. 
/// Defines spatial coordinates and basic collision rules for entities.
/// </summary>
public abstract partial class Cell : ObservableObject
{
    [ObservableProperty]
    private byte _x;

    [ObservableProperty]
    private byte _y;
    
    private bool _isPacmanWalkable;
    
    private bool _isGhostWalkable;

    /// <summary>
    /// Indicates whether the player (Pac-Man) can pass through this cell.
    /// </summary>
    public bool IsPacmanWalkable
    {
        get => _isPacmanWalkable;
        private set => _isPacmanWalkable = value;
    }

    /// <summary>
    /// Indicates whether a ghost can pass through this cell.
    /// </summary>
    public bool IsGhostWalkable
    {
        get => _isGhostWalkable;
        private set => _isGhostWalkable = value;
    }
    
    protected Cell(byte x, byte y, bool isPacmanWalkable, bool isGhostWalkable)
    {
        X = x;
        Y = y;
        IsPacmanWalkable = isPacmanWalkable;
        IsGhostWalkable = isGhostWalkable;
    }
}