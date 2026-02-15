namespace Pacman.Models.Board.Cells.Entities;

/// <summary>
/// Represents the base class for moving characters (Pac-Man and Ghosts).
/// </summary>
public abstract partial class Entity : Cell
{
    protected Entity(int x, int y) : base(x, y, true, true)
    {
    }
}