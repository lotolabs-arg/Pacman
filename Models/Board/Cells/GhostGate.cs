namespace Pacman.Models.Board.Cells;

/// <summary>
/// Represents the entrance to the ghost pen, restricting Pac-Man but allowing Ghosts.
/// </summary>
public partial class GhostGate : Cell
{
    public GhostGate(int x, int y) : base(x, y, false, true)
    {
    }
}