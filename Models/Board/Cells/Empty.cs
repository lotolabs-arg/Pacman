namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents an empty, walkable path cell on the board.
/// </summary>
public partial class Empty : Cell
{
    public Empty(int x, int y) : base(x, y, true, true)
    {
    }
}
