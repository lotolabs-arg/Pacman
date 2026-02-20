namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents a solid boundary on the board that blocks movement for all entities.
/// </summary>
public class Wall : Cell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Wall"/> class.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public Wall(byte x, byte y) : base(x, y, false, false)
    {
    }
}