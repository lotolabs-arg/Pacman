namespace Pacman.Models.Enums;

/// <summary>
/// Specifies the valid cardinal movement directions for entities on the grid.
/// </summary>
public enum Direction
{
    /// <summary>
    /// When no movement is currently intended or occurring.
    /// </summary>
    None,
    
    Up,
    Down,
    Left,
    Right
}