namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents a standard score-granting pellet.
/// </summary>
public partial class Pellet : Food
{
    public Pellet(int x, int y) : base(x, y, 10)
    {
    }
}
