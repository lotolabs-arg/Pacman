namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents an impassable wall cell on the board.
/// </summary>
public partial class Wall : Cell
{
    public Wall(int x, int y) : base(x, y, false, false)
    {
    }
}