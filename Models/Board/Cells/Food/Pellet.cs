namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents a standard dot (pellet) that grants a basic amount of points when eaten.
/// </summary>
public class Pellet : Food
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Pellet"/> class with a default value of 10 points.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public Pellet(byte x, byte y) : base(x, y, 10)
    {
    }
}