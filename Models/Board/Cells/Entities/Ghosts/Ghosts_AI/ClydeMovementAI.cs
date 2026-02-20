using System;
using System.Collections.Generic;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

/// <summary>
/// Implements distance-based AI. 
/// Clyde acts like Blinky when far away, but retreats to the bottom-left corner of the map if he gets too close to the player.
/// </summary>
public class ClydeMovementAI : BaseAI
{
    /// <inheritdoc/>
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        } 
        
        double distToPacman = Math.Sqrt(Math.Pow(ghost.X - targetPlayer.X, 2) + Math.Pow(ghost.Y - targetPlayer.Y, 2));

        byte targetX, targetY;

        if (distToPacman > 8)
        {
            targetX = targetPlayer.X;
            targetY = targetPlayer.Y;
        }
        else
        {
            targetX = 0;
            targetY = (byte)(logicalBoard.GetLength(0) - 1);
        }

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}