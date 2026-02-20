using System.Collections.Generic;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Implements predictive ambush AI. 
/// Pinky targets the tile exactly four spaces ahead of the player's current direction to cut off their path.
/// </summary>
public class PinkyMovementAI : BaseAI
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

        switch (targetPlayer.CurrentDirection)
        {
            case Direction.Up: 
                targetY -= 4;
                break;
            case Direction.Down:
                targetY += 4; 
                break;
            case Direction.Left:
                targetX -= 4; 
                break;
            case Direction.Right:
                targetX += 4;
                break;
        }

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
        
    }
}