using System.Collections.Generic;
using System.Linq;
using Pacman.Models.Enums;

namespace Pacman.Models.Board.Cells.Entities.Ghosts.Ghosts_AI;

public class InkyMovementAI : BaseAI
{
    public override void Move(Ghost ghost, Cell[,] logicalBoard, Player targetPlayer, List<Ghost> allGhosts)
    {
        if (CheckHouse(ghost, logicalBoard))
        {
            return;
        } 
        
        Ghost? blinky = allGhosts.FirstOrDefault(g => g.Name == "Blinky");

        if (blinky == null) return;

        int pivotX = targetPlayer.X;
        int pivotY = targetPlayer.Y;
        
        switch (targetPlayer.CurrentDirection)
        {
            case Direction.Up: 
                pivotY -= 2; 
                break;
            case Direction.Down: 
                pivotY += 2; 
                break;
            case Direction.Left:
                pivotX -= 2; 
                break;
            case Direction.Right: 
                pivotX += 2;
                break;
        }

        int vectorX = pivotX - blinky.X;
        int vectorY = pivotY - blinky.Y;

        int targetX = blinky.X + (vectorX * 2);
        int targetY = blinky.Y + (vectorY * 2);

        ExecuteMovement(ghost, logicalBoard, targetX, targetY);
    }
}