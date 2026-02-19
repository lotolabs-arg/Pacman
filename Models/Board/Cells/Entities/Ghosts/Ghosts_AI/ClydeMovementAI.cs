using System;
using System.Collections.Generic;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

public class ClydeMovementAI : BaseAI
{
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        } 
        
        double distToPacman = Math.Sqrt(Math.Pow(ghost.X - targetPlayer.X, 2) + Math.Pow(ghost.Y - targetPlayer.Y, 2));

        int targetX, targetY;

        if (distToPacman > 8)
        {
            targetX = targetPlayer.X;
            targetY = targetPlayer.Y;
        }
        else
        {
            targetX = 0;
            targetY = logicalBoard.GetLength(0) - 1;
        }

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}