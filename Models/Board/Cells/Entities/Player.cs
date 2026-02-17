namespace Pacman.Models.Board.Cells.Entities;

/// <summary>
/// Represents the player-controlled Pac-Man entity.
/// </summary>
public partial class Player : Entity
{
    public Player(int x, int y) : base(x, y)
    {
    }
}