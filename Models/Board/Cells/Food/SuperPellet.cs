namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents an energizer (power pellet) that grants more points and typically triggers a frightened state for ghosts.
/// </summary>
public class SuperPellet : Food
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SuperPellet"/> class with a default value of 50 points.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public SuperPellet(byte x, byte y) : base(x, y, 50)
    {
    }
}