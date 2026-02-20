namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents an empty, walkable space on the game board with no consumable items.
/// </summary>
public class Empty : Cell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Empty"/> class. 
    /// It is fully walkable by both the player and ghosts.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public Empty(byte x, byte y) : base(x, y, true, true)
    {
    }
}