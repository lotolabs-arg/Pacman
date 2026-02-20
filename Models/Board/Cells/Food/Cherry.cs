namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents a Cherry consumable. Grants 0 points but provides survival benefits 
/// and conditionally respawns basic pellets based on the current score.
/// </summary>
public class Cherry : Food
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Cherry"/> class.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public Cherry(byte x, byte y) : base(x, y, 0)
    {
    }
}