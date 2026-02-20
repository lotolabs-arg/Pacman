using System.Collections.Generic;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Implements aggressive tracking AI. 
/// Blinky continually calculates the shortest path to the exact tile the player currently occupies.
/// </summary>
public class BlinkyMovementAI : BaseAI
{
    /// <inheritdoc/>
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        }       
        
        byte targetX = targetPlayer.X;
        byte targetY = targetPlayer.Y;

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}