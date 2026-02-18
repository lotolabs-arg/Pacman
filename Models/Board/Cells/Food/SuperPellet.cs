namespace Pacman.Models.Board.Cells.Food;

/// <summary>
/// Represents a power pellet that triggers the Ghosts' Frightened state.
/// </summary>
public partial class SuperPellet : Food
{
    public SuperPellet(int x, int y) : base(x, y, 50)
    {
    }
}