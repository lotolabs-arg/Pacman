using System.Collections.Generic;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Aggressive AI logic for Blinky.
/// Target Tile: Pac-Man's exact current location.
/// </summary>
public class BlinkyMovementAI : BaseAI
{
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        }       
        
        int targetX = targetPlayer.X;
        int targetY = targetPlayer.Y;

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}