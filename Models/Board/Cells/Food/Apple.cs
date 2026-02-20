namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents an Apple consumable. Grants 0 points but provides powerful board resets 
/// and conditionally restores all lives based on mathematical score formulas.
/// </summary>
public class Apple : Food
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Apple"/> class.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public Apple(byte x, byte y) : base(x, y, 0)
    {
    }
}