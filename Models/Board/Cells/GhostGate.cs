namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents the entrance door to the ghost spawn house. 
/// It acts as a solid wall for the player, but ghosts can pass through it under specific conditions.
/// </summary>
public class GhostGate : Cell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GhostGate"/> class.
    /// </summary>
    /// <param name="x">The X coordinate on the grid.</param>
    /// <param name="y">The Y coordinate on the grid.</param>
    public GhostGate(byte x, byte y) : base(x, y, false, true)
    {
    }
}