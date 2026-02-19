using System.Collections.Generic;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

public class PinkyMovementAI : BaseAI
{
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        } 

        int targetX = targetPlayer.X;
        int targetY = targetPlayer.Y;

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