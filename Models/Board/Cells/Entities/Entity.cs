namespace Pacman.Models.Board.Cells.Entities;

/// <summary>
/// Represents a base class for all movable entities on the game board (e.g., Player, Ghosts).
/// Inherits from <see cref="Cell"/> to allow positioning within the board's coordinate system.
/// </summary>
public abstract class Entity : Cell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Entity"/> class.
    /// By default, entities are considered walkable by both the player and ghosts for collision detection purposes.
    /// </summary>
    /// <param name="x">The initial X coordinate on the grid.</param>
    /// <param name="y">The initial Y coordinate on the grid.</param>
    protected Entity(byte x, byte y) : base(x, y, true, true)
    {
    }
}